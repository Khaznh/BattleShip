public abstract class PowerUp
{
    public PowerUpType powerUpType;
    public PlayerName playerName;

    protected PowerUp(PlayerName playerName)
    {
        this.playerName = playerName;
    }

    public abstract bool Active(GridManager gridManager, IPowerUp data);

    public abstract void Preview(GridManager gridManager, IPowerUp data);
}
