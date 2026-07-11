using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ethereon.PostProcessing
{
    public class ImpactWaveFeature : ScriptableRendererFeature
    {
        public Material impactWaveMaterial;

        private ImpactWavePass pass;

        public override void Create()
        {
            pass = new ImpactWavePass(impactWaveMaterial)
            {
                renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (impactWaveMaterial == null) return;
            renderer.EnqueuePass(pass);
        }

        private class ImpactWavePass : ScriptableRenderPass
        {
            private readonly Material material;
            private RTHandle source;

            public ImpactWavePass(Material material)
            {
                this.material = material;
            }

            public void Setup(RTHandle cameraColorTarget)
            {
                source = cameraColorTarget;
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (material == null) return;

                CommandBuffer cmd = CommandBufferPool.Get("Ethereon Impact Wave");
                Blitter.BlitCameraTexture(cmd, renderingData.cameraData.renderer.cameraColorTargetHandle,
                    renderingData.cameraData.renderer.cameraColorTargetHandle, material, 0);
                context.ExecuteCommandBuffer(cmd);
                CommandBufferPool.Release(cmd);
            }
        }

        public static void TriggerWave(Vector2 screenPoint01, float strength)
        {
            var mat = Shader.Find("Ethereon/ImpactWave") != null
                ? new Material(Shader.Find("Ethereon/ImpactWave"))
                : null;
            if (mat == null) return;
            mat.SetVector("_WaveCenter", screenPoint01);
            mat.SetFloat("_WaveStrength", strength);
            mat.SetFloat("_WaveTime", 1f);
        }
    }
}
