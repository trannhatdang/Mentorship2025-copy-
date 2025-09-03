using System;

public interface IPlayable
{
    public void BeginTurn();
    public void EndTurn();
    public void Attack();
    public void HandleAtkRequest();
    public void GetHit(float inDamage, EmotionState emotionState);

}
