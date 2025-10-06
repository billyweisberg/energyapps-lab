using EnergyApps.Console.Views;
using lab.Test;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace lab
{
  public class ViewHub
  {
    readonly IUserInterface m_ui;
    readonly ConsoleViewManager m_viewManager;

    public ViewHub(IUserInterface ui, ConsoleViewManager viewManager)
    {
      m_ui = ui;
      m_viewManager = viewManager;
    }

    //Generic Views
    public EditorResults<TItem> EditProperties<TItem>(TItem obj)
    {
      var view = m_viewManager.GetView(typeof(PropertyEditorView));
      var editor = view as PropertyEditorView;

      editor.Item = obj;
      editor.LoadData();
      editor.Show();


      if (editor.Results)
      {
        return new EditorResults<TItem>((TItem)editor.Item);
      }
      else
      {
        return new EditorResults<TItem>();
      }
    }

    public bool TrySelectItem<T>(out T item, Func<T, string> getLabel, IEnumerable<T> items)
    {
      m_ui.Clear();

      //var items = m_dataAccess.GetItems<T>();
      var result = m_ui.OptionalSelect<T>("Select an item", items.OrderBy(getLabel), getLabel);

      if (result.Result != SelectorResult.Selected)
      {
        item = default;
        return false;
      }

      item = result.Item;
      return true;
    }

    //App Views
    public void ShowView<T>()
    {
      var view = m_viewManager.GetView(typeof(T));
      view.LoadData();
      view.Show();
    }
    public void ShowTestView()
    {
      var view = m_viewManager.GetView(typeof(TestView));
      view.LoadData();
      view.Show();
    }
  }
}
