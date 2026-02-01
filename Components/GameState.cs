using System;
using System.Collections.Generic;
using System.Linq;

public class GameState
{
    static GameState()
    {
        CalculateWinningPlaces();
    }

    public enum WinState { No_Winner = 0, Player1_Wins = 1, Player2_Wins = 2, Tie = 3 }

    public int PlayerTurn => TheBoard.Count(x => x != 0) % 2 + 1;
    public List<byte> TheBoard { get; private set; } = Enumerable.Repeat((byte)0, 42).ToList();
    public byte CurrentTurn => (byte)TheBoard.Count(x => x != 0);

    // Nuevas propiedades para los colores de los jugadores
    public string Player1Color { get; set; } = "#ff0000"; // Rojo por defecto
    public string Player2Color { get; set; } = "#ffaa00"; // Naranja por defecto

    public byte PlayPiece(byte column)
    {
        if (column > 6) throw new ArgumentException("Columna inválida");

        for (int row = 5; row >= 0; row--)
        {
            int index = row * 7 + column;
            if (index < 42 && TheBoard[index] == 0)
            {
                TheBoard[index] = (byte)PlayerTurn;
                return (byte)(row + 1);
            }
        }
        throw new ArgumentException("Columna llena");
    }

    public WinState CheckForWin()
    {
        if (TheBoard.Count(x => x != 0) == 42) return WinState.Tie;

        foreach (var places in WinningPlaces)
        {
            if (places.Any(p => p >= TheBoard.Count)) continue;

            var p1 = places.All(i => TheBoard[i] == 1);
            var p2 = places.All(i => TheBoard[i] == 2);
            if (p1) return WinState.Player1_Wins;
            if (p2) return WinState.Player2_Wins;
        }
        return WinState.No_Winner;
    }

    public void ResetBoard() => TheBoard = Enumerable.Repeat((byte)0, 42).ToList();

    private static List<byte[]> WinningPlaces { get; } = new();

    private static void CalculateWinningPlaces()
    {
        // Horizontal  
        for (var r = 0; r < 6; r++)
            for (var c = 0; c < 4; c++)
            {
                var places = Enumerable.Range(0, 4).Select(o => (byte)(r * 7 + c + o)).ToArray();
                if (places.Max() < 42) WinningPlaces.Add(places);
            }

        // VERTICAL CORREGIDO
        for (var c = 0; c < 7; c++)  // Todas columnas
            for (var r = 0; r <= 2; r++)  // r=0,1,2 (para cubrir filas 0-3,1-4,2-5)
            {
                var places = Enumerable.Range(0, 4).Select(o => (byte)((r + o) * 7 + c)).ToArray();
                if (places.All(p => p < 42)) WinningPlaces.Add(places);
            }

        // Diagonal  
        for (var r = 0; r < 3; r++)
            for (var c = 0; c < 4; c++)
            {
                var places = Enumerable.Range(0, 4).Select(o => (byte)(r * 7 + c + o * 8)).ToArray();
                if (places.All(p => p < 42)) WinningPlaces.Add(places);
            }

        // Diagonal  
        for (var r = 3; r < 6; r++)
            for (var c = 0; c < 4; c++)
            {
                var places = Enumerable.Range(0, 4).Select(o => (byte)(r * 7 + c + o * 6)).ToArray();
                if (places.All(p => p < 42)) WinningPlaces.Add(places);
            }
    }

}
