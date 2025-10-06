using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace EnergyApps.Console.Views
{
  public class PropertyEditorView : ConsoleViewBase
  {

    public object Item { get; set; }

    public bool Results { get; set; }

    PropertyDescriptorCollection m_descriptors;
    List<PropertyView> m_properties;

    public PropertyEditorView(IUserInterface ui) : base(ui)
    {

    }

    public override void LoadData()
    {
      m_properties = new List<PropertyView>();

      m_descriptors = TypeDescriptor.GetProperties(Item);

      foreach (PropertyDescriptor prop in m_descriptors)
      {
        if (!prop.PropertyType.IsSimpleType())
          continue;

        var converter = prop.Converter;
        if (!converter.CanConvertFrom(typeof(string)))
          continue;

        string propString = "none";
        try
        {
          var propValue = prop.GetValue(Item);
          if (propValue != null)
            propString = propValue.ToString();
        }
        catch (Exception)
        {

        }

        string name = prop.Name;
        m_properties.Add(new PropertyView(name, propString));
      }

    }

    public override void Show()
    {
      var itemList = m_properties.ToList();

      int index;

      do
      {
        UI.Clear();
        UI.WriteLine("= Edit =");
        UI.WriteLine();
        UI.WriteLine(Item.GetType().Name);
        UI.WriteLine();
        itemList.ForEach(i => UI.WriteLine((itemList.IndexOf(i) + ". ").PadRight(4, ' ') + i.Name.PadRight(25, ' ') + i.Value));
        UI.WriteLine();
        UI.WriteLine(((itemList.Count).ToString() + ". ").PadRight(4, ' ') + "Cancel");
        UI.WriteLine();
        UI.WriteLine(((itemList.Count + 1).ToString() + ". ").PadRight(4, ' ') + "Done");
        UI.WriteLine();
        string input = UI.ReadLine();

        PropertyView selectedItem;

        if (Int32.TryParse(input, out index) && index < itemList.Count)
        {
          selectedItem = itemList[index];

          EditProperty(selectedItem);
        }

      } while (index < itemList.Count);

      if (index == itemList.Count + 1)
      {
        Results = true;
      }
      else
      {
        Results = false;
      }

    }

    void EditProperty(PropertyView propertyView)
    {
      var label = $"{propertyView.Name}: ".PadRight(30) + propertyView.Value;

      UI.WriteLine(label);
      UI.WriteLine();
      UI.Write("Enter new value: ");
      UI.WriteLine();
      var entered = UI.ReadLine();

      if (string.IsNullOrEmpty(entered))
        return;

      var prop = m_descriptors.Find(propertyView.Name, true);

      var converter = prop.Converter;
      var newVal = converter.ConvertFromString(entered);
      prop.SetValue(Item, newVal);

      propertyView.Value = newVal.ToString();

      UI.WriteLine();
      UI.Write("Property changed");
      UI.WriteLine();
    }

  }
}
