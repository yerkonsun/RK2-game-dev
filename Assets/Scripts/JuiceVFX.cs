using UnityEngine;

/// <summary>
/// Small, low-cost particle bursts for the game's key feedback moments.
/// Each burst is a real Unity ParticleSystem and destroys itself when finished.
/// </summary>
public static class JuiceVFX
{
    static Material particleMaterial;

    static Material GetParticleMaterial()
    {
        if (particleMaterial != null) return particleMaterial;

        particleMaterial = Resources.Load<Material>("JuiceParticleMaterial");
        if (particleMaterial != null) return particleMaterial;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null) return null;

        particleMaterial = new Material(shader);
        particleMaterial.name = "Runtime Juice Particle Material";
        return particleMaterial;
    }

    public static void Hit(Vector3 position)
    {
        Burst(position, new Color(1f, 0.36f, 0.16f), 9, 2.8f, 0.08f, 0.42f, 0.12f);
    }

    public static void Pickup(Vector3 position)
    {
        Burst(position, new Color(1f, 0.82f, 0.22f), 12, 2.4f, 0.07f, 0.55f, 0.1f);
    }

    public static void Death(Vector3 position)
    {
        Burst(position, new Color(0.78f, 0.36f, 0.95f), 18, 3.4f, 0.09f, 0.72f, 0.16f);
    }

    public static void Landing(Vector3 position)
    {
        Burst(position, new Color(0.82f, 0.66f, 0.42f), 7, 1.8f, 0.06f, 0.32f, 0.3f);
    }

    public static void Win(Vector3 position)
    {
        Burst(position, new Color(0.35f, 1f, 0.76f), 24, 3.2f, 0.08f, 0.95f, 0.18f);
    }

    static void Burst(Vector3 position, Color color, int count, float spread, float particleSize,
        float lifetime, float radius)
    {
        Material material = GetParticleMaterial();
        if (material == null) return;

        GameObject effect = new GameObject("Juice VFX");
        effect.transform.position = position;
        ParticleSystem particles = effect.AddComponent<ParticleSystem>();
        // AddComponent can start the default system immediately. Clear that default
        // play state before changing duration and the rest of the module settings.
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystem.MainModule main = particles.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 0.2f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.72f, lifetime);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(particleSize * 0.65f, particleSize);
        main.startColor = color;
        main.gravityModifier = 0.12f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.enabled = false;

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = radius;

        ParticleSystem.VelocityOverLifetimeModule velocity = particles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.x = new ParticleSystem.MinMaxCurve(-spread, spread);
        velocity.y = new ParticleSystem.MinMaxCurve(spread * 0.25f, spread);
        velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        ParticleSystem.SizeOverLifetimeModule size = particles.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 1f), new Keyframe(1f, 0f)));

        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = fade;

        ParticleSystemRenderer renderer = effect.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sharedMaterial = material;
        renderer.sortingLayerName = "Default";
        renderer.sortingOrder = 2;

        particles.Play();
        particles.Emit(count);
    }
}
