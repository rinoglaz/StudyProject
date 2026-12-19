using UnityEngine;
using PS = UnityEngine.ParticleSystem;
using Curve = UnityEngine.ParticleSystem.MinMaxCurve;

namespace VaultFX
{
    public class HallEffects : MonoBehaviour
    {
        public Material firecloud, shimmer, shard, ember, halo;
        public Material glow, star, ribbon, stone, gold, ice;
        public Transform[] crystals;
        public bool menu;
        private PS pickup;
        private Transform hall;
        private const float Center = 22.62f;
        private static readonly Color Cyan = new Color(.12f,.88f,1f);
        private static readonly Color Violet = new Color(.55f,.15f,1f);
        private static readonly Color Flame = new Color(1,.31f,.02f);

        void Awake()
        {
            hall = new GameObject("Lab04 - Particle systems").transform;
            if (menu)
            {
                Portal(new Vector3(.69f,1.76f,6.2f), 0, 1.35f);
                return;
            }
            foreach (var crystal in crystals) Shine(crystal);
            pickup = BurstTemplate();
            // Ось X ведёт от подъёмной двери к дальнему краю зала.
            for (int side = -1; side <= 1; side += 2)
            {
                Brazier(15.5f, Center + 2.35f*side);
                Brazier(38f, Center + 2.35f*side);
                for (int i=0; i<15; i++)
                    Block("Path inlay",new Vector3(13.6f+2*i,2.026f,Center+side*1.55f),
                        new Vector3(1.68f,.035f,.065f),i<5 ? gold : ice);
            }
            Rain();
            Stars();
            Portal(new Vector3(42,4.03f,Center),90,2f);
        }

        static Gradient Fade(Color a, Color b, float opacity)
        {
            var g = new Gradient();
            g.SetKeys(new [] { new GradientColorKey(a,0), new GradientColorKey(b,1) },
                new [] { new GradientAlphaKey(opacity,0), new GradientAlphaKey(opacity*.8f,.42f),
                         new GradientAlphaKey(0,1) });
            return g;
        }

        PS Make(string title, Transform parent, Vector3 pos, Material material, float rate,
            Curve life, Curve speed, Curve size, Color from, Color to, float opacity=1)
        {
            var go = new GameObject(title);
            go.SetActive(false);
            go.transform.SetParent(parent,false);
            go.transform.localPosition = pos;
            var p = go.AddComponent<PS>();
            var m = p.main;
            m.playOnAwake = false;
            m.loop = rate>0;
            m.duration = rate>0 ? 4f : .12f;
            m.maxParticles = rate>250 ? 900 : 420;
            m.startLifetime = life;
            m.startSpeed = speed;
            m.startSize = size;
            m.startColor = Color.white;
            m.simulationSpace = ParticleSystemSimulationSpace.Local;
            var e = p.emission;
            e.enabled = true;
            e.rateOverTime = rate;
            var c = p.colorOverLifetime;
            c.enabled = true;
            c.color = new PS.MinMaxGradient(Fade(from,to,opacity));
            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = material;
            rend.renderMode = ParticleSystemRenderMode.Billboard;
            return p;
        }

        static void StartEffect(PS p)
        {
            p.gameObject.SetActive(true);
            p.Play(false);
        }

        static void Shrink(PS p, float spin)
        {
            var size = p.sizeOverLifetime;
            size.enabled = true;
            size.size = new Curve(1,AnimationCurve.Linear(0,1,1,0));
            var rot = p.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new Curve(-spin*Mathf.Deg2Rad,spin*Mathf.Deg2Rad);
        }

        static void Shape(PS p, ParticleSystemShapeType type, float radius)
        {
            var shape = p.shape;
            shape.enabled = true;
            shape.shapeType = type;
            shape.radius = radius;
        }

        void Shine(Transform crystal)
        {
            var p = Make("Crystal shine",crystal,Vector3.zero,shimmer,26,new Curve(.55f,1.15f),
                new Curve(.14f,.42f),new Curve(.16f,.34f),Color.white,Cyan);
            Shape(p,ParticleSystemShapeType.Sphere,.35f);
            var shape=p.shape; shape.radiusThickness=.18f;
            var m=p.main; m.gravityModifier=-.065f;
            Shrink(p,100);
            StartEffect(p);
        }

        PS BurstTemplate()
        {
            var p = Make("Pickup template",hall,Vector3.zero,shard,0,new Curve(.34f,.72f),
                new Curve(1.3f,3.4f),new Curve(.13f,.31f),Color.white,Cyan);
            Shape(p,ParticleSystemShapeType.Sphere,.16f);
            var e=p.emission;
            e.SetBursts(new [] { new PS.Burst(0f,(short)52) });
            var m=p.main;
            m.gravityModifier=.32f;
            m.stopAction=ParticleSystemStopAction.Destroy;
            Shrink(p,180);
            return p;
        }

        public void CollectAt(Vector3 position)
        {
            // Клон не является дочерним объектом уничтожаемого кристалла.
            var p = Instantiate(pickup,position,Quaternion.identity);
            p.name="Crystal pickup";
            StartEffect(p);
        }

        void Block(string title, Vector3 pos, Vector3 scale, Material material, bool solid=false)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = title;
            block.transform.SetParent(hall,false);
            block.transform.localPosition = pos;
            block.transform.localScale = scale;
            block.GetComponent<Collider>().enabled = solid;
            block.GetComponent<Renderer>().sharedMaterial = material;
        }

        void Brazier(float x, float z)
        {
            Vector3 foot = new Vector3(x,2,z);
            Block("Plinth",foot+Vector3.up*.12f,new Vector3(.95f,.24f,.95f),stone,true);
            Block("Stem",foot+Vector3.up*.59f,new Vector3(.56f,.72f,.56f),stone,true);
            Block("Brass band",foot+Vector3.up*.88f,new Vector3(.64f,.08f,.64f),gold);
            Block("Bowl",foot+Vector3.up*1.04f,new Vector3(1f,.22f,1f),stone,true);
            Block("Coals",foot+Vector3.up*1.16f,new Vector3(.73f,.035f,.73f),gold);
            var fire=Make("Fire",hall,foot+Vector3.up*1.18f,firecloud,85,new Curve(.5f,1.2f),
                new Curve(1,3),new Curve(.3f,.7f),new Color(1,.62f,.04f),Color.red,.84f);
            Shape(fire,ParticleSystemShapeType.Cone,.34f);
            var cone=fire.shape; cone.angle=11;
            fire.transform.localRotation=Quaternion.Euler(-90,0,0);
            Shrink(fire,45);
            var sparks=Make("Sparks",fire.transform,Vector3.zero,ember,20,new Curve(1,2),
                new Curve(2,4),new Curve(.05f,.1f),Color.yellow,Flame);
            Shape(sparks,ParticleSystemShapeType.Cone,.2f);
            var plume=sparks.shape; plume.angle=19;
            var m=sparks.main; m.gravityModifier=-.3f;
            var collision=sparks.collision;
            collision.enabled=true;
            collision.type=ParticleSystemCollisionType.World;
            collision.lifetimeLoss=1;
            Shrink(sparks,180);
            var lightSource=new GameObject("Firelight").AddComponent<Light>();
            lightSource.transform.SetParent(hall,false);
            lightSource.transform.localPosition=foot+Vector3.up*1.68f;
            lightSource.type=LightType.Point;
            lightSource.color=new Color(1,.45f,.13f);
            lightSource.range=5f;
            lightSource.intensity=3.2f;
            StartEffect(fire);
            StartEffect(sparks);
        }

        void Rain()
        {
            var rain=Make("Rain",hall,new Vector3(21,7.75f,Center),glow,500,3,0,
                new Curve(.05f,.095f),new Color(.48f,.81f,1),Cyan,.62f);
            var m=rain.main; m.gravityModifier=3;
            var box=rain.shape;
            box.enabled=true;
            box.shapeType=ParticleSystemShapeType.Box;
            box.scale=new Vector3(5,.08f,9);
            var rend=rain.GetComponent<ParticleSystemRenderer>();
            rend.renderMode=ParticleSystemRenderMode.Stretch;
            rend.velocityScale=.038f;
            rend.lengthScale=1;
            var hit=rain.collision;
            hit.enabled=true;
            hit.type=ParticleSystemCollisionType.World;
            hit.collidesWith=1;
            hit.enableDynamicColliders=false;
            hit.lifetimeLoss=1;
            hit.bounce=0;
            hit.radiusScale=.65f;
            var splash=Make("Splash",rain.transform,Vector3.zero,glow,0,.2f,new Curve(.5f,2),
                .055f,Color.white,Cyan,.7f);
            Shape(splash,ParticleSystemShapeType.Hemisphere,.055f);
            splash.transform.localRotation=Quaternion.Euler(-90,0,0);
            var sm=splash.main;
            sm.simulationSpace=ParticleSystemSimulationSpace.World;
            sm.gravityModifier=1;
            sm.maxParticles=640;
            var burst=splash.emission;
            burst.SetBursts(new [] {new PS.Burst(0f,(short)5)});
            var sub=rain.subEmitters;
            sub.enabled=true;
            sub.AddSubEmitter(splash,ParticleSystemSubEmitterType.Collision,ParticleSystemSubEmitterProperties.InheritNothing);
            splash.gameObject.SetActive(true);
            StartEffect(rain);
        }

        void Stars()
        {
            var stars=Make("Falling stars",hall,new Vector3(31,7.78f,Center+2.25f),star,5,
                new Curve(1.05f,1.38f),0,new Curve(.25f,.43f),Color.white,new Color(1,.73f,.24f));
            var shape=stars.shape;
            shape.enabled=true;
            shape.shapeType=ParticleSystemShapeType.Box;
            shape.scale=new Vector3(5,.08f,11);
            var velocity=stars.velocityOverLifetime;
            velocity.enabled=true;
            velocity.space=ParticleSystemSimulationSpace.World;
            velocity.x=0; velocity.y=-4; velocity.z=-3.2f;
            var trail=stars.trails;
            trail.enabled=true;
            trail.ratio=1;
            trail.lifetime=.8f;
            trail.minVertexDistance=.045f;
            trail.dieWithParticles=false;
            trail.widthOverTrail=new Curve(1,AnimationCurve.Linear(0,1,1,0));
            trail.colorOverLifetime=new PS.MinMaxGradient(Fade(Color.white,new Color(1,.6f,.23f),1));
            stars.GetComponent<ParticleSystemRenderer>().trailMaterial=ribbon;
            StartEffect(stars);
        }

        void Portal(Vector3 pos, float yaw, float radius)
        {
            var p=Make("Portal vortex",hall,pos,glow,100,3,new Curve(1,2),
                new Curve(.12f,.29f),Violet,Cyan);
            p.transform.localRotation=Quaternion.Euler(0,yaw,0);
            Shape(p,ParticleSystemShapeType.Circle,radius);
            var shape=p.shape; shape.radiusThickness=0;
            var v=p.velocityOverLifetime;
            v.enabled=true;
            v.space=ParticleSystemSimulationSpace.Local;
            v.orbitalZ=-2;
            v.radial=-2;
            v.speedModifier=.15f;
            StartEffect(p);
            var edge=Make("Portal rim",hall,pos,halo,145,1.15f,0,new Curve(.08f,.18f),Cyan,Violet);
            edge.transform.localRotation=p.transform.localRotation;
            Shape(edge,ParticleSystemShapeType.Circle,radius);
            var ring=edge.shape; ring.radiusThickness=.024f;
            var spin=edge.velocityOverLifetime;
            spin.enabled=true; spin.space=ParticleSystemSimulationSpace.Local; spin.orbitalZ=1;
            StartEffect(edge);
        }
    }
}
