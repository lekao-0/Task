using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskManager.Models
{
    public class TaskItem : INotifyPropertyChanged
    {
        private string _text;
        private bool _isCompleted;

        public event PropertyChangedEventHandler? PropertyChanged;

        public TaskItem(string text)
        {
            Text = text;
            CreatedAt = DateTime.Now;
            IsCompleted = false;
        }

        public string Text
        {
            get => _text;
            set
            {
                if (_text != value)
                {
                    _text = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DisplayText));
                }
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DisplayText));
                }
            }
        }

        public DateTime CreatedAt { get; set; }

        // Форматированная дата для отображения
        public string FormattedDate => CreatedAt.ToString("dd.MM.yyyy HH:mm");

        // Текст с зачёркиванием (если задача выполнена)
        public string DisplayText => IsCompleted ? $"✓ {Text}" : $"○ {Text}";

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}