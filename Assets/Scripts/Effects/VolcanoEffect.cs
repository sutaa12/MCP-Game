using UnityEngine;

namespace Effects
{
    [RequireComponent(typeof(ParticleSystem))]
    public class VolcanoEffect : MonoBehaviour
    {
        [Header("Settings")]
        public float eruptionHeight = 15f;
        public float eruptionRate = 50f;
        public Color lavaColor = new Color(1f, 0.5f, 0f); // Orange
        public Color smokeColor = new Color(0.2f, 0.2f, 0.2f, 0.5f); // Dark Grey

        [ContextMenu("Setup Volcano Effect")]
        public void SetupVolcano()
        {
            // --- Main Lava Eruption ---
            var ps = GetComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 5f;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.5f, 2.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(eruptionHeight * 0.8f, eruptionHeight * 1.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
            main.startColor = lavaColor;
            main.gravityModifier = 1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = eruptionRate;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 10f;
            shape.radius = 0.5f;

            // Color over lifetime: Bright -> Red -> Dark
            var colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { 
                    new GradientColorKey(new Color(1f, 1f, 0.5f), 0.0f), // Yellow-ish white start
                    new GradientColorKey(lavaColor, 0.2f), 
                    new GradientColorKey(Color.red, 0.6f), 
                    new GradientColorKey(new Color(0.2f, 0f, 0f), 1.0f) 
                },
                new GradientAlphaKey[] { 
                    new GradientAlphaKey(1.0f, 0.0f), 
                    new GradientAlphaKey(1.0f, 0.8f), 
                    new GradientAlphaKey(0.0f, 1.0f) 
                }
            );
            colOverLife.color = gradient;

            // Renderer
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetMaterial("Particles/Standard Unlit", "Legacy Shaders/Particles/Additive", "Mobile/Particles/Additive");

            // --- Smoke System ---
            CreateSubSystem("Smoke", SetupSmoke);

            // --- Debris/Rocks System ---
            CreateSubSystem("Debris", SetupDebris);
            
            Debug.Log("Volcano Effect configured! Press Play to see it.");
        }

        Material GetMaterial(params string[] shaderNames)
        {
            foreach (var name in shaderNames)
            {
                var shader = Shader.Find(name);
                if (shader != null) return new Material(shader);
            }
            return new Material(Shader.Find("Standard")); // Ultimate fallback
        }

        void CreateSubSystem(string name, System.Action<ParticleSystem> setupAction)
        {
            Transform child = transform.Find(name);
            GameObject go;
            if (child == null)
            {
                go = new GameObject(name);
                go.transform.SetParent(transform, false);
            }
            else
            {
                go = child.gameObject;
            }

            var ps = go.GetComponent<ParticleSystem>();
            if (ps == null) ps = go.AddComponent<ParticleSystem>();
            
            setupAction(ps);
        }

        void SetupSmoke(ParticleSystem ps)
        {
            var main = ps.main;
            main.duration = 5f;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(3f, 5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
            main.startSize = new ParticleSystem.MinMaxCurve(2f, 6f);
            main.startColor = smokeColor;
            main.gravityModifier = -0.1f; // Rise slowly
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = 20f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 25f;
            shape.radius = 1f;
            
            var colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { new GradientColorKey(smokeColor, 0f), new GradientColorKey(Color.black, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.5f, 0.2f), new GradientAlphaKey(0f, 1f) }
            );
            colOverLife.color = gradient;
            
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetMaterial("Particles/Standard Unlit", "Legacy Shaders/Particles/Alpha Blended", "Mobile/Particles/Alpha Blended");
        }

        void SetupDebris(ParticleSystem ps)
        {
            var main = ps.main;
            main.duration = 5f;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2f, 4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(10f, 18f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
            main.startColor = new Color(0.3f, 0.3f, 0.3f); // Dark Rock
            main.gravityModifier = 2.5f; // Heavy
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = 15f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 0.2f;

            var collision = ps.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.World;
            collision.bounce = 0.3f;
            collision.dampen = 0.5f;
            
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetMaterial("Standard", "Legacy Shaders/Diffuse");
        }
    }
}
