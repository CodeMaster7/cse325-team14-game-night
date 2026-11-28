
using System;
using System.Collections.Generic;

namespace BoardGamePlatform.Models;
public class GameEvent
{
    // Event information
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string GameName { get; set; } = "";
    public string Description { get; set; } = "";
    public string ImageUrl { get; set; } = "";

    // Event details
    public DateTime Date { get; set; }
    public string Location { get; set; } = "";
    public string Host { get; set; } = "";

    // Player information
    public int MaxPlayers { get; set; }
    public List<string> Players { get; set; } = new();

    // Computed properties
    public int PlayerCount => Players.Count;

    public int AvailableSpots => MaxPlayers - PlayerCount;

    public bool IsFull => PlayerCount >= MaxPlayers;

    // Check if a player has joined the event
    public bool IsJoined(string player)
    {
        return Players.Contains(player);
    }

    // Add a player to the event
    public bool Join(string player)
    {
        if (string.IsNullOrWhiteSpace(player)
            || IsFull || IsJoined(player))
        {
            return false;
        }

        Players.Add(player);
        return true;
    }

    // Remove a player from the event
    public bool Leave(string player)
    {
        if (player == Host)
        {
            return false;
        }

        return Players.Remove(player);
    }
}
