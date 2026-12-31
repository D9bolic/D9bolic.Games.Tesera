using Microsoft.AspNetCore.Components;

namespace D9bolic.TableTop.UI.Blazor.Models;

public class Game
{
    public string Name { get; set; }

    public int TeseraId { get; set; }

    public string Alias { get; set; }
    
    public string? Description { get; set; }

    public string? ShortDescription { get; set; }

    public string ImageUrl { get; set; }

    public string? NativeName { get; set; }

    public int? MinimalPlayersCount { get; set; }

    public int? MaximalPlayersCount { get; set; }

    public int? ComfortableMinimalPlayersCount { get; set; }

    public int? ComfortableMaximalPlayersCount { get; set; }
    
    public int? TimeToLearn { get; set; }

    public int? MinimalPlaytime { get; set; }

    public int? MaximalPlaytime { get; set; }

    public int BggId { get; set; }
}

public class Addon : Game
{   
    public int BaseGameTeseraId { get; set; }

    public bool IsOwned { get; set; }
}