using System.Windows.Controls;

namespace Leltarkezelo.Client.Views;

public partial class EszkozokNezet : UserControl
{
    public EszkozokNezet()
    {
        InitializeComponent();
        Kezeles.Ui.OszlopValaszto(EszkozTabla);
    }
}
