using Microsoft.AspNetCore.Components;
using WordCollector.Shared;

namespace WordCollector.Client.Pages.Shared;

public partial class ConfirmModal
{
    [Parameter] public string Title { get; set; } = "Confirmation";
    [Parameter] public string Message { get; set; } = "Are you sure you want to proceed?";
    [Parameter] public string ConfirmText { get; set; } = "Confirm";
    [Parameter] public EventCallback<(bool IsConfirmed, int Id)> OnConfirmation{ get; set; }
    private bool IsVisible { get; set; }
    private WordEntry? WordToDelete { get; set; }


    public void Show(WordEntry wordToDelete)
    {
        WordToDelete = wordToDelete; 
        IsVisible = true;
        StateHasChanged(); 
    }
    private async Task OnConfirmationChanged(bool value, int id)
    {
        IsVisible = false;
        await OnConfirmation.InvokeAsync((value, id));
    }

}
