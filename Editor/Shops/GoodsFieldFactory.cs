using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>Core's own <see cref="IGoodsFieldFactory" />.</summary>
    public sealed class GoodsFieldFactory : IGoodsFieldFactory
    {
        VisualElement IGoodsFieldFactory.Create(string label, SerializedProperty source, SerializedProperty name, bool pricedOnly)
        {
            return new WareField(label, source, name, pricedOnly);
        }
    }
}
