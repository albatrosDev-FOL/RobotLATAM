using System;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Sabre.FileBookingReader
{
    #region CustomExceptions

    /// <summary>
    /// Exception when no other applies
    /// </summary>
    [System.Serializable]
    public class GeneralFileBookingReaderException :  Exception 
    {
        public GeneralFileBookingReaderException() { }

        public GeneralFileBookingReaderException(string message) : base(message) { }

        public GeneralFileBookingReaderException(string message, Exception inner) : base(message, inner) { }

        protected GeneralFileBookingReaderException(
            System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context)
                : base(info, context) { }    
    }

    /// <summary>
    /// Exception when process a template
    /// </summary>
    [System.Serializable]
    public class TemplateFileBookingReaderException : Exception
    {
        public TemplateFileBookingReaderException() { }

        public TemplateFileBookingReaderException(string message) : base(message) { }

        public TemplateFileBookingReaderException(string message, Exception inner) : base(message, inner) { }

        protected TemplateFileBookingReaderException(
            System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }

    /// <summary>
    /// Exception when create new object from DataSet (TextReader)
    /// </summary>
    [System.Serializable]
    public class ObjectCreateFileBookingReaderException : Exception
    {
        public ObjectCreateFileBookingReaderException() { }

        public ObjectCreateFileBookingReaderException(string message) : base(message) { }

        public ObjectCreateFileBookingReaderException(string message, Exception inner) : base(message, inner) { }

        protected ObjectCreateFileBookingReaderException(
            System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }

    /// <summary>
    /// Exception when create new object from DataSet (TextReader)
    /// </summary>
    [System.Serializable]
    public class BuildSampleDataFileBookingReaderException : Exception
    {
        public BuildSampleDataFileBookingReaderException() { }

        public BuildSampleDataFileBookingReaderException(string message) : base(message) { }

        public BuildSampleDataFileBookingReaderException(string message, Exception inner) : base(message, inner) { }

        protected BuildSampleDataFileBookingReaderException(
            System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }

    #endregion
}
