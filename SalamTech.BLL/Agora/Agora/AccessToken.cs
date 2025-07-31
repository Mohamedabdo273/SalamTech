using Force.Crc32;
using System;
using System.IO;

namespace SalamTech.BLL.Agora
{
    public class AccessToken
    {
        private string _appId = "8c6a0bb92eb943b28327bb286bd0b03f";
        private string _appCertificate = "e9a3e126443e4c278e349b7f15e82028";
        private string _channelName;//"SalatakTest1"
        private string _uid = "0";
        private uint _ts = 1111111;
        private uint _salt = 1;
        private byte[] _signature;
        private uint _crcChannelName;
        private uint _crcUid;
        private byte[] _messageRawContent;
        public PrivilegeMessage message = new PrivilegeMessage();
        
        
        private uint _expiredTs = 1446455471;
        public AccessToken( string channelName ,string appId,string appCertificate)
        {
            _appId = appId;
            _appCertificate = appCertificate;
            _channelName = channelName;
           // _uid = uid;
        }
        public AccessToken(string channelName)
        {
            
            _channelName = channelName;
            // _uid = uid;
        }
        
        public AccessToken( string channelName,string appId, string appCertificate, string uid, uint ts, uint salt)
        {
            this._appId = appId;
            this._appCertificate = appCertificate;
            this._channelName = channelName;
            this._uid = uid;
            this._ts = ts;
            this._salt = salt;
        }
        

        
        //public void testGenerateDynamicKey()
        //{
        //    string expected = "006970CA35de60c44645bbae8a215061b33IACV0fZUBw+72cVoL9eyGGh3Q6Poi8bgjwVLnyKSJyOXR7dIfRBXoFHlEAABAAAAR/QQAAEAAQCvKDdW";
        //    AccessToken token = new AccessToken(_appId, _appCertificate, _channelName, _uid, _ts, _salt);
        //    token.message.ts = _ts;
        //    token.message.salt = _salt;
        //    token.addPrivilege(Privileges.kJoinChannel, _expiredTs);

        //    string result = token.build();
        //    Assert.Equal(expected, result);
        //}
        public void addPrivilege(Privileges kJoinChannel, uint expiredTs)
        {
            this.message.messages.Add((ushort)kJoinChannel, expiredTs);
        }

        public string build()
        {
            //if (!Utils.isUUID(this.appId))
            //{
            //    return "";
            //}

            //if (!Utils.isUUID(this.appCertificate))
            //{
            //    return "";
            //}

            this._messageRawContent = Utils.pack(this.message);
            this._signature = generateSignature(_appCertificate
                    , _appId
                    , _channelName
                    , _uid
                    , _messageRawContent);

            this._crcChannelName = Crc32Algorithm.Compute(this._channelName.GetByteArray());
            this._crcUid = Crc32Algorithm.Compute(this._uid.GetByteArray());

            PackContent packContent = new PackContent(_signature, _crcChannelName, _crcUid, this._messageRawContent);
            byte[] content = Utils.pack(packContent);
            return getVersion() + this._appId + Utils.base64Encode(content);
        }
        public static String getVersion()
        {
            return "006";
        }

        public static byte[] generateSignature(String appCertificate
                , String appID
                , String channelName
                , String uid
                , byte[] message)
        {

            using (var ms = new MemoryStream())
            using (BinaryWriter baos = new BinaryWriter(ms))
            {
                baos.Write(appID.GetByteArray());
                baos.Write(channelName.GetByteArray());
                baos.Write(uid.GetByteArray());
                baos.Write(message);
                baos.Flush();

                byte[] sign = DynamicKeyUtil.encodeHMAC(appCertificate, ms.ToArray(), "SHA256");
                return sign;
            }
        }
    }
}
