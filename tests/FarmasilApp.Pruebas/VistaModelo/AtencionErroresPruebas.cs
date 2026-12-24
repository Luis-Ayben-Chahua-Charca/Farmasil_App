using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>DEC-145: qué se hace con un error que ninguna pantalla controló.</summary>
public sealed class AtencionErroresPruebas
{
    private readonly Reloj _reloj = new();
    private readonly List<string> _avisos = new();
    private readonly AtencionErrores _atencion;
    private Action? _duranteElAviso;
    private int _cierres;

    public AtencionErroresPruebas() =>
        _atencion = new AtencionErrores(
            _reloj,
            aviso =>
            {
                _avisos.Add(aviso);
                _duranteElAviso?.Invoke();
            },
            () => _cierres++)
        {
            Iniciada = true,
        };

    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-012")]
    public void UnErrorSeAvisaSinSuTextoYNoCierra()
    {
        Fallar();

        Assert.Equal(new[] { AtencionErrores.Inesperado }, _avisos);
        Assert.DoesNotContain("detalle técnico", _avisos[0], StringComparison.Ordinal);
        Assert.Equal(0, _cierres);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-012")]
    public void SinVentanaPrincipalAvisaQueNoPudoIniciarseYCierra()
    {
        _atencion.Iniciada = false;

        Fallar();

        Assert.Equal(new[] { AtencionErrores.SinIniciar }, _avisos);
        Assert.Equal(1, _cierres);
    }

    [Theory]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-012")]
    [InlineData(30, 1)]
    [InlineData(31, 0)]
    public void ElTerceroEnUnMinutoCierra(int segundosEntreErrores, int cierres)
    {
        for (var i = 0; i < 3; i++)
        {
            Fallar();
            _reloj.Avanzar(TimeSpan.FromSeconds(segundosEntreErrores));
        }

        Assert.Equal(cierres == 1 ? AtencionErrores.Repetido : AtencionErrores.Inesperado, _avisos[^1]);
        Assert.Equal((3, cierres), (_avisos.Count, _cierres));
    }

    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-012")]
    public void ConElAvisoAbiertoLosDemasNoAvisanPeroCuentan()
    {
        _duranteElAviso = () =>
        {
            _duranteElAviso = null;
            Fallar();
        };
        Fallar();
        Assert.Equal((1, 0), (_avisos.Count, _cierres));

        Fallar();

        Assert.Equal(new[] { AtencionErrores.Inesperado, AtencionErrores.Repetido }, _avisos);
        Assert.Equal(1, _cierres);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-012")]
    public void UnaVezCerrandoNoVuelveAAvisar()
    {
        _atencion.Iniciada = false;
        Fallar();
        _atencion.Iniciada = true;
        Fallar();

        Assert.Equal((1, 1), (_avisos.Count, _cierres));
    }

    private void Fallar() => _atencion.Atender(new InvalidOperationException("detalle técnico"));

    private sealed class Reloj : TimeProvider
    {
        private DateTimeOffset _ahora = new(2026, 12, 24, 10, 0, 0, TimeSpan.Zero);

        public void Avanzar(TimeSpan tiempo) => _ahora += tiempo;

        public override DateTimeOffset GetUtcNow() => _ahora;
    }
}
