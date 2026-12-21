using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace LabFive
{
    public static class BuildLab
    {
        const string Root = "Assets/Lab05/";
        const string Stage = "Assets/Scenes/Lab05.unity";
        const string Menu = "Assets/Scenes/MainMenu05.unity";
        static readonly string[] Motions = {"Idle","Run","Jump","Punch","Wave","Dance"};
        static readonly string[] Extra = {"Dash","Crouch","CrouchWalk"};
        static string FilePath(string name) => Root+"Mixamo/"+name+".fbx";

        [MenuItem("Tools/Lab 05/Build")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene=EditorSceneManager.OpenScene(Stage,OpenSceneMode.Single);
            var motor=UnityEngine.Object.FindFirstObjectByType<DungeonLab.DungeonPlayer>();
            var ui=UnityEngine.Object.FindFirstObjectByType<QuestUI>();
            if (!motor || !ui) throw new Exception("Check Lab05 and the previous lab files.");
            var list=EditorBuildSettings.scenes.Where(x=>x.path!=Stage && x.path!=Menu).ToList();
            list.Insert(0,new EditorBuildSettingsScene(Stage,true));
            list.Insert(0,new EditorBuildSettingsScene(Menu,true));
            EditorBuildSettings.scenes=list.ToArray();
            if (!UnityEngine.Object.FindFirstObjectByType<IntroDirector>())
            {
                MakeIntro(ui,motor);
                AssetDatabase.SaveAssets();
                EditorSceneManager.SaveScene(scene);
            }
            var missing=Motions.Concat(Extra).Concat(new[]{"Hero"}).Where(n=>!System.IO.File.Exists(FilePath(n))).ToArray();
            if (missing.Length>0)
            {
                EditorUtility.DisplayDialog("Lab 05","Вступление создано. Для персонажа добавь в Assets/Lab05/Mixamo файлы FBX и повтори Build. Не хватает "+string.Join(", ",missing),"OK");
                return;
            }
            if (!motor.GetComponent<HeroMotion>()) AddHero(motor,ui.GetComponent<Camera>());
            InstallMovement(motor.GetComponent<HeroMotion>().hero);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Lab05 ready. Play MainMenu05 or Lab05.");
        }

        static void MakeIntro(QuestUI ui,DungeonLab.DungeonPlayer motor)
        {
            var root=new GameObject("Intro - The Crystal Vault");
            var director=root.AddComponent<PlayableDirector>();
            director.playOnAwake=false;
            director.extrapolationMode=DirectorWrapMode.None;
            var timeline=ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(timeline,AssetDatabase.GenerateUniqueAssetPath(Root+"Intro.playable"));
            director.playableAsset=timeline;
            var rig=new GameObject("Dolly");
            rig.transform.SetParent(root.transform,false);
            var camera=new GameObject("IntroCamera").AddComponent<Camera>();
            camera.transform.SetParent(rig.transform,false);
            camera.transform.localPosition=new Vector3(.15f,1.9f,-8.35f);
            camera.enabled=false;
            camera.fieldOfView=57f;
            camera.nearClipPlane=.05f;
            var crystal=GameObject.Find("Crystal 1");
            var gem=crystal.transform.Find("Spinner");
            Position(timeline,director,rig,"IntroCamera","Dolly",camera.transform.localPosition,
                new Vector3(1.25f,1.84f,-7.28f),new Vector3(.85f,1.75f,-6.72f));
            Position(timeline,director,crystal,"Spinner","Crystal",new Vector3(0,-.67f,0),
                new Vector3(0,.39f,0),Vector3.zero);
            var sign=new GameObject("Objective",typeof(RectTransform),typeof(Canvas));
            sign.transform.SetParent(root.transform,false);
            var canvas=sign.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.WorldSpace;
            canvas.worldCamera=camera;
            var rect=sign.GetComponent<RectTransform>();
            rect.sizeDelta=new Vector2(860,130);
            rect.localScale=Vector3.one*.0036f;
            rect.position=new Vector3(.85f,2.48f,-4.08f);
            var text=new GameObject("Caption",typeof(RectTransform),typeof(Text)).GetComponent<Text>();
            var tr=text.rectTransform;
            tr.SetParent(rect,false);
            tr.anchorMin=Vector2.zero; tr.anchorMax=Vector2.one;
            tr.offsetMin=tr.offsetMax=Vector2.zero;
            text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize=47;
            text.fontStyle=FontStyle.Bold;
            text.alignment=TextAnchor.MiddleCenter;
            text.text="Собери три кристалла";
            text.gameObject.AddComponent<Outline>().effectColor=Color.black;
            var activation=timeline.CreateTrack<ActivationTrack>(null,"Objective");
            activation.postPlaybackState=ActivationTrack.PostPlaybackState.Inactive;
            var show=activation.CreateDefaultClip();
            show.start=.8; show.duration=4.5;
            director.SetGenericBinding(activation,sign);
            sign.SetActive(false);
            var sound=root.AddComponent<AudioSource>();
            sound.playOnAwake=false;
            sound.spatialBlend=0;
            var track=timeline.CreateTrack<AudioTrack>(null,"Crystal chimes");
            var clip=track.CreateClip<AudioPlayableAsset>();
            var audio=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Intro.wav");
            if (!audio) throw new Exception("Intro.wav missing");
            ((AudioPlayableAsset)clip.asset).clip=audio;
            clip.start=0; clip.duration=6;
            director.SetGenericBinding(track,sound);
            var intro=root.AddComponent<IntroDirector>();
            intro.director=director; intro.shot=camera; intro.gameplay=ui.GetComponent<Camera>();
            intro.player=motor; intro.ui=ui; intro.title=sign; intro.gem=gem;
            EditorUtility.SetDirty(timeline);
            EditorUtility.SetDirty(clip.asset);
        }

        static void Position(TimelineAsset timeline,PlayableDirector director,GameObject parent,
            string child,string name,Vector3 from,Vector3 middle,Vector3 end)
        {
            var anim=new AnimationClip {name=name,frameRate=30};
            for(int i=0;i<3;i++)
            {
                var curve=new AnimationCurve(new Keyframe(0,from[i]),new Keyframe(3,middle[i]),new Keyframe(6,end[i]));
                curve.SmoothTangents(1,0);
                var binding=EditorCurveBinding.FloatCurve(child,typeof(Transform),"m_LocalPosition."+"xyz"[i]);
                AnimationUtility.SetEditorCurve(anim,binding,curve);
            }
            AssetDatabase.CreateAsset(anim,AssetDatabase.GenerateUniqueAssetPath(Root+name+".anim"));
            var track=timeline.CreateTrack<AnimationTrack>(null,name);
            track.trackOffset=TrackOffset.ApplySceneOffsets;
            var clip=track.CreateClip(anim);
            clip.start=0; clip.duration=6;
            var animator=parent.AddComponent<Animator>();
            animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            director.SetGenericBinding(track,animator);
        }

        static GameObject Import(string name,Avatar avatar)
        {
            string path=FilePath(name);
            var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            if (!importer) throw new Exception(path);
            importer.animationType=ModelImporterAnimationType.Human;
            importer.avatarSetup=avatar ? ModelImporterAvatarSetup.CopyFromOther : ModelImporterAvatarSetup.CreateFromThisModel;
            if (avatar) importer.sourceAvatar=avatar;
            importer.importAnimation=avatar!=null;
            importer.SaveAndReimport();
            if (avatar)
            {
                importer=(ModelImporter)AssetImporter.GetAtPath(path);
                var clips=importer.defaultClipAnimations;
                if (clips.Length==0) throw new Exception("No animation in "+path);
                var clip=clips.FirstOrDefault(c=>c.takeName=="mixamo.com") ?? clips[0];
                clip.name=name;
                clip.loopTime=name=="Idle" || name=="Run" || name=="Wave";
                clip.lockRootRotation=true;
                clip.lockRootPositionXZ=true;
                clip.lockRootHeightY=true;
                if (name=="Dash")
                {
                    // The middle of the supplied take contains a forward roll.
                    clip.firstFrame=20;
                    clip.lastFrame=59;
                    clip.lockRootPositionXZ=false;
                    clip.lockRootRotation=false;
                    clip.keepOriginalPositionY=true;
                }
                if (name=="Crouch" || name=="CrouchWalk")
                {
                    clip.loopTime=true;
                    clip.keepOriginalPositionY=true;
                }
                importer.clipAnimations=new[]{clip};
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        static void InstallMovement(Animator animator)
        {
            var controller=animator.runtimeAnimatorController as AnimatorController;
            if (!controller || !animator.avatar) throw new Exception("Check the Hero controller and avatar.");
            var machine=controller.layers[0].stateMachine;
            for(int i=0;i<Extra.Length;i++)
            {
                string name=Extra[i];
                Import(name,animator.avatar);
                var clip=AssetDatabase.LoadAllAssetsAtPath(FilePath(name)).OfType<AnimationClip>().First(c=>c.name==name);
                var state=machine.states.Select(x=>x.state).FirstOrDefault(x=>x.name==name);
                if (!state) state=machine.AddState(name,new Vector3(860,75+i*125,0));
                state.motion=clip;
                state.speed=name=="Dash" ? clip.length / DungeonLab.DungeonPlayer.DashDuration : 1f;
                EditorUtility.SetDirty(state);
            }
            EditorUtility.SetDirty(machine);
            EditorUtility.SetDirty(controller);
        }

        static void AddHero(DungeonLab.DungeonPlayer motor,Camera camera)
        {
            var model=Import("Hero",null);
            var avatar=AssetDatabase.LoadAllAssetsAtPath(FilePath("Hero")).OfType<Avatar>().FirstOrDefault(a=>a.isValid && a.isHuman);
            if (!avatar) throw new Exception("Hero.fbx must be a valid Mixamo T-pose with a Humanoid avatar");
            var clips=Motions.Select(name=>{
                Import(name,avatar);
                return AssetDatabase.LoadAllAssetsAtPath(FilePath(name)).OfType<AnimationClip>().First(c=>c.name==name);
            }).ToArray();
            var controller=AnimatorController.CreateAnimatorControllerAtPath(AssetDatabase.GenerateUniqueAssetPath(Root+"Hero.controller"));
            controller.AddParameter("Speed",AnimatorControllerParameterType.Float);
            foreach (string action in Motions.Skip(2)) controller.AddParameter(action,AnimatorControllerParameterType.Trigger);
            var machine=controller.layers[0].stateMachine;
            var states=new AnimatorState[Motions.Length];
            for(int i=0;i<Motions.Length;i++)
            {
                states[i]=machine.AddState(Motions[i],new Vector3(300+(i%2)*280,75+i/2*125,0));
                states[i].motion=clips[i];
                if (Motions[i]=="Jump") states[i].speed=clips[i].length/.65f;
            }
            machine.defaultState=states[0];
            for(int i=2;i<Motions.Length;i++)
            {
                for(int j=0;j<2;j++) Link(states[j],states[i],AnimatorConditionMode.If,0,Motions[i]);
                var back=states[i].AddTransition(states[0]);
                back.hasExitTime=true; back.exitTime=Motions[i]=="Wave" ? 2.9f : .97f; back.duration=.08f; back.hasFixedDuration=true;
            }
            Link(states[0],states[1],AnimatorConditionMode.Greater,0f,"Speed");
            Link(states[1],states[0],AnimatorConditionMode.Less,.1f,"Speed");
            Link(states[5],states[2],AnimatorConditionMode.If,0,"Jump");
            Link(states[5],states[1],AnimatorConditionMode.Greater,0,"Speed");
            var visual=(GameObject)PrefabUtility.InstantiatePrefab(model);
            visual.transform.SetParent(motor.transform,false);
            visual.transform.localPosition=Vector3.down;
            var animator=visual.GetComponent<Animator>() ?? visual.AddComponent<Animator>();
            animator.avatar=avatar; animator.runtimeAnimatorController=controller;
            animator.applyRootMotion=false;
            // Convert embedded standard materials to external URP assets on the instance.
            var lit=Shader.Find("Universal Render Pipeline/Lit");
            if (lit)
            {
                var converted=new System.Collections.Generic.Dictionary<Material,Material>();
                foreach (var renderer in visual.GetComponentsInChildren<Renderer>(true))
                {
                    var slots=renderer.sharedMaterials;
                    for(int i=0;i<slots.Length;i++)
                    {
                        var old=slots[i];
                        if (!old || old.shader==lit) continue;
                        if (!converted.TryGetValue(old,out var mat))
                        {
                            mat=new Material(lit);
                            if (old.HasProperty("_MainTex")) mat.SetTexture("_BaseMap",old.GetTexture("_MainTex"));
                            if (old.HasProperty("_Color")) mat.SetColor("_BaseColor",old.GetColor("_Color"));
                            AssetDatabase.CreateAsset(mat,AssetDatabase.GenerateUniqueAssetPath(Root+"HeroSurface.mat"));
                            converted.Add(old,mat);
                        }
                        slots[i]=mat;
                    }
                    renderer.sharedMaterials=slots;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                }
            }
            var pivot=new GameObject("LookPivot").transform;
            pivot.SetParent(motor.transform,false);
            pivot.localPosition=new Vector3(0,.57f,0);
            motor.cameraTransform=pivot;
            camera.nearClipPlane=.05f;
            var follow=motor.gameObject.AddComponent<HeroMotion>();
            follow.hero=animator; follow.motor=motor; follow.pivot=pivot; follow.view=camera;
            PrefabUtility.RecordPrefabInstancePropertyModifications(animator);
            PrefabUtility.RecordPrefabInstancePropertyModifications(visual.transform);
            EditorUtility.SetDirty(controller);
        }

        static void Link(AnimatorState source,AnimatorState target,AnimatorConditionMode mode,float threshold,string parameter)
        {
            var t=source.AddTransition(target);
            t.hasExitTime=false; t.hasFixedDuration=true; t.duration=.1f;
            t.AddCondition(mode,threshold,parameter);
        }
    }
}
