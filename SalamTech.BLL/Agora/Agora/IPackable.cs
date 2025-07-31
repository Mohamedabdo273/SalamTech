namespace SalamTech.BLL.Agora
{
    public interface IPackable
    {
        ByteBuf marshal(ByteBuf outBuf);
    }
}
