public class BombSpawner : Spawner<Bomb>
{
    protected override void ActionOnGet(Bomb bomb)
    {
        base.ActionOnGet(bomb);
        bomb.TimeExpired += ReleaseItem;
    }

    protected override void ActionOnRelease(Bomb bomb)
    {
        base.ActionOnRelease(bomb);
        bomb.TimeExpired -= ReleaseItem;
    }
}