namespace GameGear.Core
{
    public enum RolUsuario
    {
        Cliente,
        Administrador
    }

    public enum EstadoPedido
    {
        Procesando,
        Enviado,
        ListoParaRecoger,
        Entregado
    }

    public enum MedioPago
    {
        Tarjeta,
        YapePlin,
        Contraentrega,
        Ninguno
    }

    public enum TipoEntrega
    {
        RecojoEnTienda,
        Delivery
    }
}
