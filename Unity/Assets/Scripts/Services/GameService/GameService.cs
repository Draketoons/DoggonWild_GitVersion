using UnityEngine;

public class GameService : IGameService
{
    public int playerOneStarCount { get; private set; }
    public int playerTwoStarCount { get; private set; }

    public int winningPlayerIndex { get; private set; }
    public string minigamePlayed { get; private set; }

    public bool CheckIfPlayerWinsGame()
    {
        if (playerOneStarCount >= 3 || playerTwoStarCount >= 3)
        {
            return true;
        }

        return false;
    }

    public void IncreaseStarCount(int playerIndex)
    {
        if (playerIndex == 0)
        {
            playerOneStarCount++;
        }
        else if (playerIndex == 1)
        {
            playerTwoStarCount++;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void RestartGame()
    {
        playerOneStarCount = 0;
        playerTwoStarCount = 0;
    }

    public void SetPauseGame(bool paused)
    {
        if (paused)
        {
            Time.timeScale = 0;
            return;
        }
        Time.timeScale = 1;
    }

    public void SetPostMinigameInfo(int playerIndex, string pet)
    {
        winningPlayerIndex = playerIndex;
        minigamePlayed = pet;
    }
}
