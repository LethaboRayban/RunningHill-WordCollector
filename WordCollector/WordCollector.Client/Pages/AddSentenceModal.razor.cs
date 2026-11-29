using Microsoft.AspNetCore.Components;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using WordCollector.Shared;
using static System.Net.WebRequestMethods;

namespace WordCollector.Client.Pages
{
    public partial class AddSentenceModal
    {
        [Parameter] public EventCallback<List<WordEntry>> OnSave { get; set; }
        [Parameter] public bool IsSaving { get; set; }
        private bool IsVisible { get; set; }
        private string SentenceInput { get; set; } = string.Empty;
        private List<WordEntry> ExtractedWords { get; set; } = new();

        public void Show()
        {
            SentenceInput = string.Empty;
            ExtractedWords.Clear();
            IsVisible = true;
            StateHasChanged();
        }

        public void Close()
        {
            IsVisible = false;
            StateHasChanged();
        }

        private void ExtractWords()
        {
            if (string.IsNullOrWhiteSpace(SentenceInput)) return;

            // Regex matches words (including apostrophes/hyphens) and strips punctuation
            var matches = Regex.Matches(SentenceInput, @"\b[\w'-]+\b");

            ExtractedWords = matches
                .Select(m => m.Value)
                .Distinct(StringComparer.OrdinalIgnoreCase) 
                .Select(word => new WordEntry
                {
                    Word = word,
                    WordType = WordType.Noun
                })
                .ToList();
        }

        private void RemoveWord(WordEntry entry)
        {
            ExtractedWords.Remove(entry);
        }

        private async Task HandleSaveClick()
        {
            // Pass a copy of the list up to the parent component
            await OnSave.InvokeAsync(ExtractedWords.ToList());
        }
    }
}
