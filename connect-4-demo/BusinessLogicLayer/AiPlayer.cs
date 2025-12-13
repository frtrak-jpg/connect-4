namespace BusinessLogicLayer;

public interface AiPlayer
{

    int ChooseMove(ECellState[,] boardSnapshot, bool nextMoveByRed, GameConfig config);
}

