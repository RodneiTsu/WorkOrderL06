using WorkOrderL06.ServiceReference1;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace WorkOrderL06
{
    public class WebService
    {
        public readonly HttpRequestMessageProperty customerHeader = new HttpRequestMessageProperty();
        public readonly WebServiceTestSoapClient client = new WebServiceTestSoapClient("WebServiceTestSoap");

        public WebService()
        {
            customerHeader.Headers.Add("X-Type", "L06");
            customerHeader.Headers.Add("X-Customer", "ASUS");
        }

        public ReturnDefault SFIS_CHECK_STATUS(string motherBoardSerialNumber, string stationGroup)
        {
            using (new OperationContextScope(client.InnerChannel))
            {
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = customerHeader;

                return client.SFIS_CHECK_STATUS(motherBoardSerialNumber, stationGroup);
            }
        }

        public ReturnData SFIS_GET_DATA(string motherBoardSerialNumber)
        {
            using (new OperationContextScope(client.InnerChannel))
            {
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = customerHeader;

                return client.SFIS_GET_DATA(motherBoardSerialNumber);
            }
        }

        public ReturnDefault SFIS_LOGIN(string operatorId, string password, string productionLine, string stationGroup, string hostname)
        {
            using (new OperationContextScope(client.InnerChannel))
            {
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = customerHeader;

                return client.SFIS_LOGIN(operatorId, password, productionLine, stationGroup, hostname);
            }
        }

        public ReturnDefault SFIS_LOGOUT(string motherBoardSerialNumber, string operatorId, string productionLine, string stationGroup, string hostname, string statusCode)
        {
            using (new OperationContextScope(client.InnerChannel))
            {
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = customerHeader;

                return client.SFIS_LOGOUT(motherBoardSerialNumber, operatorId, productionLine, stationGroup, hostname, statusCode);
            }
        }

        public ReturnMotherBoxLabeData SFIS_LOGOUT_WEIGHT(SendLogoutWeight data)
        {
            using (new OperationContextScope(client.InnerChannel))
            {
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = customerHeader;

                return client.SFIS_LOGOUT_WEIGHT(data);
            }
        }

        public ReturnDefault SFIS_RESET_MOTHERBOX(string motherBoxId)
        {
            using (new OperationContextScope(client.InnerChannel))
            {
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = customerHeader;

                return client.SFIS_RESET_MOTHERBOX(motherBoxId);
            }
        }

        public ReturnDefault SFIS_SEND_DATA(DeviceLog data)
        {
            using (new OperationContextScope(client.InnerChannel))
            {
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = customerHeader;

                return client.SFIS_SEND_DATA(data);
            }
        }

    }
}
