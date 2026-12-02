using System;
using FMODUnity;
using UnityEngine;

public sealed class GameAudioFeedback : IDisposable
{
    private readonly GameManager game;
    private readonly GridManager grid;
    private bool warnedLowTime;
    public GameAudioFeedback(GameManager game,GridManager grid)
    {
        this.game=game; this.grid=grid;
        game.LevelStarted+=OnLevelStarted;
        game.MatchResolved+=OnMatch;
        game.TileBroken+=OnTileBroken;
        game.InvalidMatch+=OnInvalidMatch;
        game.TileSelected+=OnTileSelected;
        game.GameEnded+=OnGameEnded;
        game.TimeChanged+=OnTimeChanged;
    }
    private void Play(EventReference sound) { CafeSound.PlayEvent(sound); }
    private void OnLevelStarted()
    {
        warnedLowTime=false;
        var ui=UnityEngine.Object.FindObjectOfType<UIManager>();
        if(ui) ui.PlayGameplayMusic();
    }
    private void OnMatch(int points,float bonus,Vector2 position)
    {
        Play(grid.sfxMatch);
        if(game.Combo%5==0) Play(grid.sfxCombo);
    }
    private void OnTileBroken(TileState state)
    {
        if(state==TileState.Ice) Play(grid.sfxWaterBreak);
        else if(state==TileState.Barrier) Play(grid.sfxStoneBreak);
    }
    private void OnTimeChanged(float remaining,float limit)
    {
        if(!warnedLowTime && remaining>0 && remaining<limit && remaining<=10 && game.State==GameState.Playing)
        { warnedLowTime=true; CafeSound.Play(CafeSoundCue.LowTime); }
    }
    private void OnInvalidMatch() { Play(grid.sfxError); }
    private void OnTileSelected() { Play(grid.sfxClick); }
    private void OnGameEnded(bool won)
    {
        var ui=UnityEngine.Object.FindObjectOfType<UIManager>();
        if(ui) ui.StopGameplayMusic();
        Play(won ? grid.winSound : grid.loseSound);
    }
    public void Dispose()
    {
        game.LevelStarted-=OnLevelStarted;
        game.MatchResolved-=OnMatch;
        game.TileBroken-=OnTileBroken;
        game.InvalidMatch-=OnInvalidMatch;
        game.TileSelected-=OnTileSelected;
        game.GameEnded-=OnGameEnded;
        game.TimeChanged-=OnTimeChanged;
    }
}
