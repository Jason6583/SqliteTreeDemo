using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SqliteTreeDemo.Commons
{
    public abstract class BindableBase : INotifyPropertyChanged
    {
        protected BindableBase()
        {

        }
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChangedEventHandler propertyChangedEventHandler = this.PropertyChanged;
            if (propertyChangedEventHandler != null)
            {
                propertyChangedEventHandler(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            bool flag;
            if (!object.Equals(storage, value))
            {
                storage = value;
                this.OnPropertyChanged(propertyName);
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }
        protected bool SetProperty<T>(ref T storage,T value, Action<T, T> onValueChanged, [CallerMemberName] string propertyName = null)
        {
            bool flag;
            if (!object.Equals(storage, value))
            {
                T arg = storage;
                storage = value;
                onValueChanged?.Invoke(arg, value);
                this.OnPropertyChanged(propertyName);
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }

        protected bool SetProperty<T>(ref T field, T newValue, Action onValueChanged, string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, newValue))
            {
                return false;
            }
            field = newValue;
            onValueChanged?.Invoke();
            OnPropertyChanged(propertyName);
            return true;
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
