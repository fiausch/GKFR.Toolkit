public class DriftTutorialState : IGTutorialState
{
	public ETutorialState OnAttempt = ETutorialState.Drift_TryAgain;

	public ETutorialState OnBlue = ETutorialState.Drift_NotBad;

	public ETutorialState OnRed = ETutorialState.Drift_Perfect;

	public override ETutorialState NextState => GameMode.DriftSuccessLevel switch
	{
		3 => OnRed, 
		2 => OnBlue, 
		1 => OnAttempt, 
		_ => NextState, 
	};
}
