using Blazor.Sonner.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using System.Diagnostics.Metrics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using WordCollector.Client.Pages.Shared;
using WordCollector.Shared;

namespace WordCollector.Client.Pages;

public partial class Home
{
    [Inject] private HttpClient _http { get; set; } = default!;
    [Inject] private ToastService _toastService { get; set; } = default!;
    [Inject] private ILogger<Home> Logger { get; set; } = default!;

    private List<WordEntry>? words = new List<WordEntry>();
    private bool isModalVisible;
    private string modalTitle = string.Empty;
    private Dictionary<string, object>? formParameters;
    private string SearchTerm { get; set; } = string.Empty;
    private PaginationState pagination = new() { ItemsPerPage = 10 };
    private bool isLoading = true;
    private string? errorMessage;

    private ConfirmModal deleteDialog = default!;
    private WordEntry? WordToDelete;

    private AddSentenceModal sentenceModal = default!;
    private bool isSaving;

    //filtering
    private IQueryable<WordEntry> FilteredWords => words
       .Where(e => string.IsNullOrWhiteSpace(SearchTerm) ||
                   e.Word.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
       .AsQueryable();

    private readonly JsonSerializerOptions jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    protected override async Task OnInitializedAsync() => await LoadWords();

    private async Task LoadWords()
    {
        try
        {
            isLoading = true;
            var getWords = await _http.GetAsync("api/words");
            getWords.EnsureSuccessStatusCode();

            words = await getWords.Content.ReadFromJsonAsync<List<WordEntry>>();
            Logger.LogInformation("Words loaded successfully!");
            _toastService.Success("Words loaded successfully!");
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Error fetching data");
            _toastService.Error($"Error fetching data: {ex.Message}");
        }

        catch (Exception ex)
        {
            Logger.LogError(ex, "Something went wrong");
            _toastService.Error($"Something went wrong: {ex.Message}");
        }
        finally
        {
            isLoading = false;
        }
    }
    private void ClearSearch()
    {
        SearchTerm = string.Empty;
    }

    private void OpenWordEntryModal(WordEntry? wordToEdit)
    {
        bool isNew = wordToEdit is null;
        modalTitle = isNew ? "Add New Word" : "Edit Word";


        var model = isNew
            ? new WordEntry()
            : new WordEntry
            {
                Id = wordToEdit!.Id,
                Word = wordToEdit.Word,
                WordType = wordToEdit.WordType
            };

        formParameters = new Dictionary<string, object>
        {
            { nameof(WordForm.WordEntry), model },
            { nameof(WordForm.OnValidSave), EventCallback.Factory.Create<WordEntry>(this, HandlWordEntrySaved) }
        };

        isModalVisible = true;
    }

    private async Task HandlWordEntrySaved(WordEntry wordEntry)
    {
        await (wordEntry.Id == 0 ? CreateWord(wordEntry) : EditWord(wordEntry));
    }

    private async Task EditWord(WordEntry wordEntry)
    {
        try
        {
            var editWordResponse = await _http.PutAsJsonAsync("api/words", wordEntry, jsonOptions);
            editWordResponse.EnsureSuccessStatusCode();

            Logger.LogInformation("Updated Word successfully");
            _toastService.Success("Updated Word successfully");
            await LoadWords();

        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Error fetching data");
            _toastService.Error($"Error fetching data: {ex.Message}");
        }

        catch (Exception ex)
        {
            Logger.LogError(ex, "Something went wrong");
            _toastService.Error($"Something went wrong: {ex.Message}");
        }
    }

    private async Task CreateWord(WordEntry wordEntry)
    {
        try
        {
            var createWordResponse = await _http.PostAsJsonAsync("api/words", wordEntry, jsonOptions);
            createWordResponse.EnsureSuccessStatusCode();

            Logger.LogInformation("Created Word successfully");
            _toastService.Success("Created Word successfully");
            await LoadWords();

        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            Logger.LogError(ex, "Word already exsits");
            _toastService.Error($"Word already exsits");
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Error fetching data");
            _toastService.Error($"Error fetching data: {ex.Message}");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Something went wrong");
            _toastService.Error($"Something went wrong: {ex.Message}");
        }
    }

    private async Task SaveExtractedWordsAsync(List<WordEntry> newWords)
    {
        isSaving = true;

        try
        {
            var response = await _http.PostAsJsonAsync("api/words/batch", newWords);
            response.EnsureSuccessStatusCode();

            _toastService.Success("Created Words successfully");
            sentenceModal.Close();
            await LoadWords();
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Error fetching data");
            _toastService.Error($"Error fetching data: {ex.Message}");
        }

        catch (Exception ex)
        {
            Logger.LogError(ex, "Something went wrong");
            _toastService.Error($"Something went wrong: {ex.Message}");
        }
        finally
        {
            isSaving = false;
        }
    }

    private void OpenDeleteModal(WordEntry wordToDelete)
    {
        WordToDelete = wordToDelete;
        deleteDialog.Show(wordToDelete);
    }

    private async Task ConfirmDelete((bool Confirmed, int Id) args)
    {
        if (args.Confirmed)
        {
            try
            {
                var response = await _http.DeleteAsync($"api/words/{args.Id}");
                response.EnsureSuccessStatusCode();

                Logger.LogInformation("Word deleted successfully.");
                _toastService.Success("Word deleted successfully.");
                await LoadWords();
            }
            catch (HttpRequestException ex)
            {
                Logger.LogError(ex, "Error fetching data");
                _toastService.Error($"Error deleting data: {ex.Message}");
            }

            catch (Exception ex)
            {
                Logger.LogError(ex, "Something went wrong");
                _toastService.Error($"Something went wrong: {ex.Message}");
            }

        }
    }
}
