using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeopleSoftClientWS
{
    public class PeopleSoftWS
    {
        private peopleSoftWS.CK_CLIETREGREQ_WSVERSION_1 objWSPS;
        public void getZipCode()
        {
            objWSPS = new peopleSoftWS.CK_CLIETREGREQ_WSVERSION_1();
            objWSPS.CK_CLIETREGREQ_WS.MsgData = "<soapenv:Envelope xmlns:soapenv=""""https://clicktime.symantec.com/3WPtym7JzU3JtxqbocNAf8s6H2?u=http%3A%2F%2Fschemas.xmlsoap.org%2Fsoap%2Fenvelope%2F%26quot; xmlns:ck="https://clicktime.symantec.com/3BipoJQpqjsVcVw8XrKXAnf6H2?u=http%3A%2F%2Fxmlns.oracle.com%2FEnterprise%2FTools%2Fschemas%2FCK_CUSTCONREQ_WS.VERSION_1%2522%253E
< soapenv:Header />< soapenv:Body >< ck:CK_CUSTCONREQ_WS >< ck:FieldTypes >< ck:CK_ROOT_WS class="R"><!--Optional:--><ck:ERROR_FLAG type = "CHAR" />< !--Optional:--><ck:ERRNUM type = "NUMBER" />< !--Optional:--><ck:ERROR_MESSAGE_TXT type = "CHAR" /></ ck:CK_ROOT_WS><ck:CK_CUSTCONREQWS class="R"><!--Optional:--><ck:SETID type = "CHAR" />< !--Optional:--><ck:CUST_ID type = "CHAR" /></ ck:CK_CUSTCONREQWS><ck:PSCAMA class="R"><!--Optional:--><ck:LANGUAGE_CD type = "CHAR" />< !--Optional:--><ck:AUDIT_ACTN type = "CHAR" />< !--Optional:--><ck:BASE_LANGUAGE_CD type = "CHAR" />< !--Optional:--><ck:MSG_SEQ_FLG type = "CHAR" />< !--Optional:--><ck:PROCESS_INSTANCE type = "NUMBER" />< !--Optional:--><ck:PUBLISH_RULE_ID type = "CHAR" />< !--Optional:--><ck:MSGNODENAME type = "CHAR" /></ ck:PSCAMA></ck:FieldTypes><ck:MsgData><!--Zero or morerepetitions:--><ck:Transaction><ck:CK_ROOT_WS class="R"><!--Optional:--><ck:ERROR_FLAG IsChanged = "?" >?</ ck : ERROR_FLAG >< !--Optional:-->
<ck:ERRNUM IsChanged = "?" >?</ ck : ERRNUM >< !--Optional:--><ck:ERROR_MESSAGE_TXT IsChanged = "?" >?</ ck : ERROR_MESSAGE_TXT >< ck:CK_CUSTCONREQWS class="R"><!--Optional:-->
<ck:SETID IsChanged = "?" > ALKOS </ ck:SETID><!--Optional:--><ck:CUST_ID IsChanged = "?" > 466556 </ ck:CUST_ID></ck:CK_CUSTCONREQWS><!--Optional:--><ck:PSCAMA class="R"><!--Optional:--><ck:LANGUAGE_CD IsChanged = "?" >?</ ck : LANGUAGE_CD >< !--Optional:--><ck:AUDIT_ACTN IsChanged = "?" >?</ ck : AUDIT_ACTN >< !--Optional:--><ck:BASE_LANGUAGE_CD IsChanged = "?" >?</ ck : BASE_LANGUAGE_CD >< !--Optional:--><ck:MSG_SEQ_FLG IsChanged = "?" >?</ ck : MSG_SEQ_FLG >< !--Optional:--><ck:PROCESS_INSTANCEIsChanged="?">?</ck:PROCESS_INSTANCE><!--Optional:--><ck:PUBLISH_RULE_IDIsChanged="?">?</ck:PUBLISH_RULE_ID><!--Optional:--><ck:MSGNODENAME IsChanged = "?" >?</ ck : MSGNODENAME ></ ck:PSCAMA></ck:CK_ROOT_WS><ck:PSCAMA class="R"><!--Optional:--><ck:LANGUAGE_CDIsChanged="?">?</ck:LANGUAGE_CD>
<!--Optional:--><ck:AUDIT_ACTN IsChanged = "?" >?</ ck : AUDIT_ACTN >< !--Optional:--><ck:BASE_LANGUAGE_CD IsChanged = "?" >?</ ck : BASE_LANGUAGE_CD >< !--Optional:--><ck:MSG_SEQ_FLG IsChanged = "?" >?</ ck : MSG_SEQ_FLG >< !--Optional:--><ck:PROCESS_INSTANCE IsChanged = "?" >?</ ck : PROCESS_INSTANCE >< !--Optional:--><ck:PUBLISH_RULE_IDIsChanged="?">?</ck:PUBLISH_RULE_ID><!--Optional:--><ck:MSGNODENAME IsChanged = "?" >?</ ck : MSGNODENAME ></ ck:PSCAMA></ck:Transaction></ck:MsgData></ck:CK_CUSTCONREQ_WS></soapenv:Body></soapenv:Envelope>
";


        }
    }
}
