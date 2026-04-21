namespace ZKT;

public interface IZKEM
{
    bool Connect_Net(string ipAddress, int port);
    bool ReadAllGLogData(int machineNumber);
    bool SSR_GetGeneralLogData(int machineNumber, ref string enrollNumber, ref int verifyMode, ref int inOutMode, ref int year, ref int month, ref int day, ref int hour, ref int minute, ref int second, ref int workCode);
}
