namespace ZKT;

public class ZKEMWrapper : IZKEM
{
    private readonly ZkSoftwareEU.CZKEUEMNetClass _objCZKEM = new ZkSoftwareEU.CZKEUEMNetClass();

    public bool Connect_Net(string ipAddress, int port) => _objCZKEM.Connect_Net(ipAddress, port);
    public bool ReadAllGLogData(int machineNumber) => _objCZKEM.ReadAllGLogData(machineNumber);
    public bool SSR_GetGeneralLogData(int machineNumber, ref string enrollNumber, ref int verifyMode, ref int inOutMode, ref int year, ref int month, ref int day, ref int hour, ref int minute, ref int second, ref int workCode)
    {
        return _objCZKEM.SSR_GetGeneralLogData(machineNumber, ref enrollNumber, ref verifyMode, ref inOutMode, ref year, ref month, ref day, ref hour, ref minute, ref second, ref workCode);
    }
}
