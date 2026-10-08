using CTe.CTeOSDocumento.Common;
using System;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using System.Xml.Serialization;

namespace NFe.Wsdl.ConsultaCadastro.DEMAIS_UFs
{
    public class CadConsultaCadastro4 : INfeServico
    {
        //Envelope SOAP para envio
        private SoapEnvelope soapEnvelope;

        //Configurações do WSDL para estabelecimento da comunicação
        private WsdlConfiguracao configuracao;

        public CadConsultaCadastro4(string url, X509Certificate certificado, int timeOut)
        {
            configuracao = new WsdlConfiguracao()
            {
                Url = url,
                CertificadoDigital = new X509Certificate2(certificado),
                TimeOut = timeOut
            };
        }

        [Obsolete("Não utilizar na nfe 4.0")]
        public nfeCabecMsg nfeCabecMsg { get; set; }

        public XmlNode Execute(XmlNode nfeDadosMsg)
        {
            soapEnvelope = new SoapEnvelope()
            {
            };

            soapEnvelope.body = new ResponseBody<XmlNode>
            {
                nfeDadosMsg = nfeDadosMsg
            };

            var retorno = RequestBuilderAndSender.Execute(soapEnvelope, configuracao,
                actionUrn: "http://www.portalfiscal.inf.br/nfe/wsdl/CadConsultaCadastro4/consultaCadastro",
                // SEFAZ-MG devolve o retorno em consultaCadastro4Result em vez de nfeResultMsg
                responseElementName: configuracao.Url.IndexOf("fazenda.mg.gov.br", StringComparison.OrdinalIgnoreCase) >= 0 ? "consultaCadastro4Result" : "nfeResultMsg"
                ).FirstChild;

            // SEFAZ-MG manda o retConsCad sem o namespace da NF-e (herda o do wsdl), o que quebra a desserialização
            const string nsNfe = "http://www.portalfiscal.inf.br/nfe";
            if (retorno != null && retorno.NamespaceURI != nsNfe)
            {
                var documento = new XmlDocument();
                documento.LoadXml(retorno.OuterXml.Replace("xmlns=\"" + retorno.NamespaceURI + "\"", "xmlns=\"" + nsNfe + "\""));
                retorno = documento.DocumentElement;
            }
            return retorno;
        }

        /// <summary>
        /// Classe base para a serialização no formato do envelope SOAP.
        /// </summary>
        [XmlRoot(ElementName = "Envelope", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
        public class SoapEnvelope : CommonSoapEnvelope
        {
            [XmlElement(ElementName = "Body", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
            public ResponseBody<XmlNode> body { get; set; }
        }

        /// <summary>
        /// Classe para o corpo do Envelope SOAP
        /// </summary>
        public class ResponseBody<T> : CommonResponseBody
        {
            [XmlElement(Namespace = "http://www.portalfiscal.inf.br/nfe/wsdl/CadConsultaCadastro4")]
            public T nfeDadosMsg { get; set; }
        }
    }
}
