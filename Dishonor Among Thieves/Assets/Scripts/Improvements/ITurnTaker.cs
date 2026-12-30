public interface ITurnTaker
{
    string DisplayName { get; }
    void StartTurn();
    void EndTurn();
}