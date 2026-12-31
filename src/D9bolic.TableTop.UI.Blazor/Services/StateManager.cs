using Blazorise;
using D9bolic.TableTop.UI.Blazor.Models;

namespace D9bolic.TableTop.UI.Blazor.Services;

public interface IStateManager
{
    bool IsLoading { get; set; }
    
    bool IsInitialized { get; set; }

    List<Game> Addons { get;  set;}

    List<Game> Games { get; set; }
}

public class StateManager : IStateManager
{
    public bool IsLoading { get; set; }

    public bool IsInitialized { get; set; }

    public List<Game> Addons { get; set; } = [];

    public List<Game> Games { get; set; } = [];
}