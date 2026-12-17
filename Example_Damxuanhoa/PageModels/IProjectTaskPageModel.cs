using CommunityToolkit.Mvvm.Input;
using Example_Damxuanhoa.Models;

namespace Example_Damxuanhoa.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}