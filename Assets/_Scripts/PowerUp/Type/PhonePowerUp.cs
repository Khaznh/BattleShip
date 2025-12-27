using UnityEngine;

public class PhonePowerUp : PowerUp
{
    private PlayerName ownerPlayerName;

    public PhonePowerUp(PlayerName playerName) : base(playerName)
    {
        powerUpType = PowerUpType.Phone;
        powerUpCategory = PowerUpCategory.Support;
    }

    public override bool Active(GridManager gridManager, IPowerUp data)
    {
        var phoneDate = data as IPhonePowerUp;
        int countShip = gridManager.PhonePowerUpActive(phoneDate.x, phoneDate.y, phoneDate.direction);

        Debug.Log("Phone PowerUp Active: Revealed Ships Count = " + countShip);

        ownerPlayerName = gridManager.playerName == PlayerName.A ? PlayerName.B : PlayerName.A;

        TalkManager.Instance.Talk($"Phone PowerUp Active: there is {countShip} ships cell remaining", ownerPlayerName);

        return true;
    }

    public override void Preview(GridManager gridManager, IPowerUp data)
    {
        IPhonePowerUp powerUpData = data as IPhonePowerUp;
        gridManager.ShowPhonePowerUpPreview(powerUpData.x, powerUpData.y, powerUpData.direction);
    }
}
