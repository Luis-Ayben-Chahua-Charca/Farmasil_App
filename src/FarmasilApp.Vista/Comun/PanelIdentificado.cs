using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace FarmasilApp.Vista.Comun;

/// <summary>
/// Border que UI Automation sí encuentra: lleva los identificadores de panel (PNL) y tarjeta (CRD) de la guía (DEC-104).
/// </summary>
/// <remarks>
/// Border, StackPanel y DockPanel no tienen par de automatización, así que el AutomationId que llevan no se ve
/// (AUD-PAN-003, 040 y 044). Este control solo cambia el par: es de tipo Group y aparece en las vistas Raw y Control.
/// Los hijos se siguen leyendo del árbol visual. No añade lógica ni cambia el aspecto del Border.
/// Uso: en lugar del Border que lleva el identificador, o envolviendo al panel que lo llevaba.
/// </remarks>
public sealed class PanelIdentificado : Border
{
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new ParPanelIdentificado(this);
    }

    private sealed class ParPanelIdentificado(PanelIdentificado panel) : FrameworkElementAutomationPeer(panel)
    {
        protected override AutomationControlType GetAutomationControlTypeCore()
        {
            return AutomationControlType.Group;
        }

        protected override string GetClassNameCore()
        {
            return nameof(PanelIdentificado);
        }

        protected override bool IsControlElementCore()
        {
            return true;
        }

        protected override bool IsContentElementCore()
        {
            return true;
        }
    }
}
