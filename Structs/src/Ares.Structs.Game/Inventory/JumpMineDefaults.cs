namespace Ares.Structs.Game.Inventory;

/// <summary>The class defaults of <c>UDeployableItem</c> that a mine takes where its item class sets none of them.</summary>
public static class JumpMineDefaults
{
    /// <summary><c>DeployRange</c>, in centimetres.</summary>
    public const double DeployRange = 1000;

    /// <summary><c>CooldownAfterDeploy</c>, in seconds.</summary>
    public const double Cooldown = 0.5;

    /// <summary><c>StartDeploymentTimestamp</c> while nothing is being put down.</summary>
    public const double NotPlacing = -1;
}
