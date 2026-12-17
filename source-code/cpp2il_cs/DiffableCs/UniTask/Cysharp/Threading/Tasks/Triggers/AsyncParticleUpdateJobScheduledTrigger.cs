namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncParticleUpdateJobScheduledTrigger : AsyncTriggerBase<ParticleSystemJobData>
{

	public AsyncParticleUpdateJobScheduledTrigger() { }

	[NullableContext(1)]
	public IAsyncOnParticleUpdateJobScheduledHandler GetOnParticleUpdateJobScheduledAsyncHandler() { }

	[NullableContext(1)]
	public IAsyncOnParticleUpdateJobScheduledHandler GetOnParticleUpdateJobScheduledAsyncHandler(CancellationToken cancellationToken) { }

	private void OnParticleUpdateJobScheduled(ParticleSystemJobData particles) { }

	public UniTask<ParticleSystemJobData> OnParticleUpdateJobScheduledAsync() { }

	public UniTask<ParticleSystemJobData> OnParticleUpdateJobScheduledAsync(CancellationToken cancellationToken) { }

}

