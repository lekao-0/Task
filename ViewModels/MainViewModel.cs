using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TaskManager.Models;

namespace TaskManager.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<TaskItem> _tasks;
        private string _newTaskText;

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel()
        {
            _tasks = new ObservableCollection<TaskItem>();
            _newTaskText = string.Empty;

            // Инициализация команд
            AddTaskCommand = new RelayCommand(_ => AddTask(), _ => CanAddTask);
            DeleteTaskCommand = new RelayCommand(task => DeleteTask(task as TaskItem));
            ToggleTaskCommand = new RelayCommand(task => ToggleTask(task as TaskItem));
        }

        // Коллекция задач
        public ObservableCollection<TaskItem> Tasks
        {
            get => _tasks;
            set
            {
                _tasks = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalTasks));
                OnPropertyChanged(nameof(ActiveTasks));
                OnPropertyChanged(nameof(CompletedTasks));
            }
        }

        // Текст новой задачи
        public string NewTaskText
        {
            get => _newTaskText;
            set
            {
                if (_newTaskText != value)
                {
                    _newTaskText = value;
                    OnPropertyChanged();
                    (AddTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        // Статистика
        public int TotalTasks => Tasks.Count;
        public int ActiveTasks => Tasks.Count(t => !t.IsCompleted);
        public int CompletedTasks => Tasks.Count(t => t.IsCompleted);

        // Команды
        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand ToggleTaskCommand { get; }

        // Проверка возможности добавления задачи
        private bool CanAddTask => !string.IsNullOrWhiteSpace(NewTaskText);

        // Добавление задачи
        private void AddTask()
        {
            if (!CanAddTask) return;

            Tasks.Add(new TaskItem(NewTaskText.Trim()));
            NewTaskText = string.Empty; // Очищаем поле ввода
            
            UpdateStatistics();
        }

        // Удаление задачи
        private void DeleteTask(TaskItem? task)
        {
            if (task != null && Tasks.Contains(task))
            {
                Tasks.Remove(task);
                UpdateStatistics();
            }
        }

        // Переключение состояния выполнения
        private void ToggleTask(TaskItem? task)
        {
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                UpdateStatistics();
            }
        }

        // Обновление статистики
        private void UpdateStatistics()
        {
            OnPropertyChanged(nameof(TotalTasks));
            OnPropertyChanged(nameof(ActiveTasks));
            OnPropertyChanged(nameof(CompletedTasks));
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Расширение RelayCommand для возможности ручного обновления CanExecute
    public static class RelayCommandExtensions
    {
        public static void RaiseCanExecuteChanged(this RelayCommand command)
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}