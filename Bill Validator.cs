    #region Bill Validator
    /// <summary>
	/// Poll response data
	/// </summary>
	public struct whValPollResponse
	{
		/// <summary>Poll event  (see: <see cref="whValPollEvent"/>)</summary>
		public whValPollEvent Status;         
		/// <summary>Index of accepted coin - only valid if Status == whValPollEvent.Bill</summary>
		public int BillIndex;
		/// <summary>Sorter path of accepted Bill - only valid if Status == whValPollEvent.Bill</summary>        
		public int BillPosition;
	}
	
	/// <summary>
	/// Bill positions
	/// </summary>
	public enum whValBillPosition
	{
    	Stacked,
    	Escrow

	}

	/// <summary>
    /// Bill selector poll events
    /// </summary>
    public enum whValPollEvent
    {
        /// <summary>A Bill was accepted.</summary>
        Bill = 512,              
        /// <summary>Device was reset.</summary>
        Reset = 513,              
        /// <summary>Unknown event.</summary>
        Unknown = 514,
        /// <summary>Return lever pushed.</summary>
        Return = 254,              
        /// <summary>Nothing to report.</summary>
        Null = 0,
        /// <summary>Reject: Bill not recognized.</summary>
        BillReject = 1,             
        /// <summary>Reject: Bill inhibited (see: <see cref="whValectorComm.MasterInhibit"/>, <see cref="whValectorComm.SetBillInhibit"/>).</summary>
        BillInhibit = 2,
        /// <summary>Reject: follow up Bill.</summary>
        FollowUp = 8,
        /// <summary>Device busy.</summary>
        Busy = 13,
        /// <summary>Bill too slow.</summary>
        BillJam = 19,
        /// <summary>Bill on a string.</summary>
        BillOnString = 20,              
    }

    /// <summary>
    /// Properties of a Bill in the selector
    /// </summary>
    public struct whValBillValue            {
        /// <summary>Value of the Bill</summary>
        public double Value;
        /// <summary>Two letter currency ID</summary>
        public string ID;
    }
    /// <summary>
    ///  Status of a Bill in the selector
    /// </summary>
    public struct whValBillStatus      
    {
        /// <summary>Inhibit status </summary>
        public bool Inhibit;
        /// <summary>Escrow enable</summary>
        public bool Escrow;
    }

    /// <summary>
    /// wh Bill Selector Communication class
    /// </summary>
    public class whValidatorComm : whUSBCashComm
    {
        #region Constructor/Destructor
        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks>
        /// Sets some default values.
        /// </remarks>
        public whValidatorComm()
        {
            Address = VALIDATOR_ADR;
        }
        #endregion


        /// <summary>Maximum number of poll events</summary>
        public const int MaxPollEvents = 5;
        /// <summary>
        /// Master Inhibit status
        /// </summary>
        /// <remarks>
        /// Setting it to "true" inhibits acceptance of all bills.
        /// Setting it to "false" enables only acceptance of bills enabled
        /// by <see cref="SetBillInhibit"/>
        /// </remarks>
        public bool MasterInhibit
        {
            get { return GetMasterInhibit(); }
            set { SetMasterInhibit(value); }
        }
        
        #region Private variables
        // Constants
        internal const byte VALIDATOR_ADR = 40;
        #endregion

        /// <summary>
        /// Retrieves values and currency IDs of the 16 Bills.
        /// </summary>
        /// <param name="currvals">Array of <see cref="whValBillValue"/>, must have at least 16 elements</param>
        /// <returns>
        /// <see cref="whCashErrors.Ok"/> if successful otherwise an error code.
        /// </returns>
        public whCashErrors GetBillValues(ref whValBillValue[] currvals)
        {
            int i;
            if (currvals.Length < 16) return whCashErrors.WrongParameter;
            for (i = 0; i < 16; i++)
            {
                currvals[i] = GetBillValue(i);
                if (lasterr != whCashErrors.Ok) return lasterr;
            }
            return lasterr;
        }
        /// <summary>
        /// Retrieves the current inhibit status, sorter path and security status of the 16 bills
        /// </summary>
        /// <param name="currvals">Array of <see cref="whValBillStatus"/> - must have at least 16 elements</param>
        /// <returns>
        /// <see cref="whCashErrors.Ok"/> if successful otherwise an error code.
        /// </returns>
        public whCashErrors GetBillStates(ref whValBillStatus[] currvals)
        {
            int i;
            ushort inh, esc, msk;

            if (currvals.Length < 16) return whCashErrors.WrongParameter;

            inh = (ushort)GetLongResponse(230);
            if (lasterr != whCashErrors.Ok) return lasterr;
            esc = (ushort)GetLongResponse(152);
            if (lasterr != whCashErrors.Ok) return lasterr;

            msk = 0x0001;
            for (i = 0; i < 16; i++)
            {
                currvals[i].Inhibit = (inh & msk) != 0;
                currvals[i].Escrow = (esc & msk) == 0;
                msk <<= 1;
                if (lasterr != whCashErrors.Ok) return lasterr;
            }
            return lasterr; 
        }

        /// <summary>
        /// Sets the inhibit status of the 16 Bills.
		/// </summary>
		/// <remarks>
		/// On power on all Bills are inhibited. 
		/// Use <see cref="GetBillValues"/> to identify available Bill values and currencies
		/// and <see cref="GetBillStates"/> to determine current inhibit status.
		/// </remarks>
        /// <param name="currvals">
        /// Array of <see cref="whValBillStatus"/> - must have at least 16 elements.
        /// Only then <see cref="whValBillStatus.Inhibit"/> field will be used.
        /// </param>
        /// <returns>
        /// <see cref="whCashErrors.Ok"/> if successful otherwise an error code.
        /// </returns>
        public whCashErrors SetBillInhibit(whValBillStatus[] currvals)
        {
            int i;
            uint inh, msk;
            whUSBCDataBlock sdta = new whUSBCDataBlock();
            whUSBCDataBlock rdta = new whUSBCDataBlock();

            if (currvals.Length < 16) return whCashErrors.WrongParameter;
            msk = 0x0001;
            inh = 0x0000;
            for (i = 0; i < 16; i++)
            {
                if (currvals[i].Inhibit)inh |= msk;
                msk <<= 1;
            }
            sdta.DataLength = 2;
            sdta.Header = 231;
            sdta.Data[0] = (byte)(inh & 0x00ff);
            sdta.Data[1] = (byte)((inh >> 8) & 0x00ff);
            lasterr = TalkUSB(sdta, ref rdta);
            return lasterr; 
        }
        /// <summary>
        /// Sets the escrow status of the 16 Bills.
		/// </summary>
		/// <remarks>
		/// On power on override status for all Bills is set to "false". 
		/// Use <see cref="GetBillValues"/> to identify available Bill values and currencies
		/// and <see cref="GetBillStates"/> to determine current escrow status.
		/// </remarks>
        /// <param name="currvals">
        /// Array of <see cref="whValBillStatus"/> - must have at least 16 elements.
		/// Only then <see cref="whValBillStatus.Escow"/> field will be used.
		/// </param>
        /// <returns>
        /// <see cref="whCashErrors.Ok"/> if successful otherwise an error code.
        /// </returns>
        public whCashErrors SetBillOverride(whValBillStatus[] currvals)
        {
            int i;
            uint ovr, msk;
            whUSBCDataBlock sdta = new whUSBCDataBlock();
            whUSBCDataBlock rdta = new whUSBCDataBlock();

            if (currvals.Length < 16) return whCashErrors.WrongParameter;
            msk = 0x0001;
            ovr = 0xffff;
            for (i = 0; i < 16; i++)
            {
                if (currvals[i].Override) ovr &= ~msk;
                msk <<= 1;
            }
            sdta.DataLength = 2;
            sdta.Header = 153;
            sdta.Data[0] = (byte)(ovr & 0x00ff);
            sdta.Data[1] = (byte)((ovr >> 8) & 0x00ff);
            lasterr = TalkUSB(sdta, ref rdta);
            return lasterr;
        }

        /// <summary>
        /// Polls the device to retrieve current events.
		/// </summary>
		/// <remarks>
        /// Up to 5 events can be retrieved. Poll should be performed app. every
        /// 200msecs otherwise events especially credit may be lost.
        /// </remarks>
        /// If <see cref="whValPollResponse.Status"/> == <see cref="whValPollEvent.Bill"/> 
        /// use <see cref="whValPollResponse.BillIndex"/>
        /// to retrieve further information from the arrays returned by <see cref="GetBillValues"/> and
        /// <see cref="GetBillStates"/>.
        /// </remarks>
        /// <param name="pollresps">
        /// Array of <see cref="whValPollResponse"/>, must have at least 5 elements
        /// </param>
        /// <param name="evts">
        /// Number of events since last poll, the first "evts" elements of pollresps are valid.
        /// </param>
        /// <returns>
        /// <see cref="whCashErrors.Ok"/> if successful otherwise an error code.
        /// </returns>
        public whCashErrors PollSelector(ref whValPollResponse[] pollresps, out int evts)
        {
            int i;
            whUSBCDataBlock sdta = new whUSBCDataBlock();
            whUSBCDataBlock rdta = new whUSBCDataBlock();

            evts = 0;
            if (pollresps.Length < 5) return whCashErrors.WrongParameter;
            sdta.DataLength = 0;
            sdta.Header = 159;
            lasterr = TalkUSB(sdta, ref rdta);
            if (lasterr != whCashErrors.Ok) return lasterr;
            if (rdta.DataLength != 11)  // Wrong data format
            {
                lasterr =  whCashErrors.DataFormat;
                return lasterr;
            }
            if (rdta.Data[0] == 0)      // Just reset
            {
                pollresps[0].Status = whValPollEvent.Reset;
                pollresps[0].BillIndex = -1;
                pollresps[0].BillPath = -1;
                //evtctr = 1;
                return lasterr;
            }
            if (rdta.Data[0] >= evtctr) // Get number of events since last poll
                evts = rdta.Data[0] - evtctr;
            else evts = (255 - evtctr) + rdta.Data[0];
            evtctr = rdta.Data[0];
            if (evts > 5)               // More than 5 events since last poll
            {
                lasterr = whCashErrors.EventsLost;
                evts = 5;
            }
            for (i = 0; (i < evts) && (i < pollresps.GetUpperBound(0)); i++)
            {
                if (rdta.Data[i * 2 + 1] == 0)
                {
                    try
                    {
                        pollresps[i].Status = (whValPollEvent)rdta.Data[i * 2 + 2];
                    }
                    catch (System.Exception) { pollresps[1].Status = whValPollEvent.Unknown; }
                    pollresps[i].BillIndex = -1;
                    pollresps[i].BillPath = -1;
                }
                else
                {
                    pollresps[i].Status = whValPollEvent.Bill;
                    pollresps[i].BillIndex = (rdta.Data[i * 2 + 1] - 1) & 0x000f;
                    pollresps[i].BillPath = rdta.Data[i * 2 + 2];
                }
            }
            return lasterr;
        }

        #region Private methodes
        // Get Bill value
        #region Value factor characters
        internal struct ValueFactorEntry
        {
            public ValueFactorEntry(char facc, double face)
            {
                FactorChar = facc;
                Factor = Math.Pow(10, face);
            }
            public char FactorChar;
            public double Factor;
        }
        internal ValueFactorEntry[] ValueFactors = new ValueFactorEntry[]
        {
            new ValueFactorEntry('m', -3),
            new ValueFactorEntry(' ', 0),
            new ValueFactorEntry('.', 0),
            new ValueFactorEntry('K', 3),
            new ValueFactorEntry('M', 6),
            new ValueFactorEntry('G', 9),
        };
        #endregion
        internal whValBillValue GetBillValue(int Billno)
        {
            whValBillValue rval = new whValBillValue();
            int i;
            double fac;
            string Billid, valstr;
            char facch;

            rval.Value = 0;
            rval.ID = "";
            Billid = GetBillIDStr(Billno);
            if (lasterr != whCashErrors.Ok) return rval;

            // Analyse Bill string
            // ID
            rval.ID = Billid.Substring(0, 2);
            // Value
            valstr = "";
            facch = ' ';
            for (i = 2; i < 5; i++)
            {
                if (Char.IsDigit(Billid[i]))
                {
                    valstr += Billid[i];
                }
                else
                {
                    valstr += ','; // nifo.NumberDecimalSeparator;
                    facch = Billid[i];
                }
            }
            try
            {
                rval.Value = (double)(Convert.ToDouble(valstr) / 100);
            }
            catch (System.Exception)
            {
                rval.Value = 0;
                rval.ID = "";
                return rval;
            }
            fac = 1;
            for (i = 0; i < ValueFactors.Length; i++)
            {
                if (ValueFactors[i].FactorChar == facch)
                {
                    fac = ValueFactors[i].Factor;
                    break;
                }
            }
            rval.Value *= fac;
            return rval;
        }
        internal string GetBillIDStr(int Billno)
        {
            int i;
            string devresp;
            whUSBCDataBlock sdta = new whUSBCDataBlock();
            whUSBCDataBlock rdta = new whUSBCDataBlock();

            sdta.DataLength = 1;
            sdta.Header = 184;
            sdta.Data[0] = (byte)(Billno + 1);
            devresp = "";
            lasterr = TalkUSB(sdta, ref rdta);
            if (lasterr != whCashErrors.Ok) return devresp;

            for (i = 0; i < rdta.DataLength; i++)
                devresp += (char)rdta.Data[i];

            return devresp;
        }
        internal byte GetSorterPath(int Billno)
        {
            whUSBCDataBlock sdta = new whUSBCDataBlock();
            whUSBCDataBlock rdta = new whUSBCDataBlock();

            sdta.DataLength = 1;
            sdta.Header = 209;
            sdta.Data[0] = (byte)(Billno + 1);
            lasterr = TalkUSB(sdta, ref rdta);
            if (lasterr != whCashErrors.Ok) return 0xff;
            return rdta.Data[0];
        }
        // Others
        internal void SetMasterInhibit(bool mival)
        {
            whUSBCDataBlock sdta = new whUSBCDataBlock();
            whUSBCDataBlock rdta = new whUSBCDataBlock();

            sdta.DataLength = 1;
            sdta.Header = 228;
            if (mival)
                sdta.Data[0] = 0;
            else sdta.Data[0] = 1;
            lasterr = TalkUSB(sdta, ref rdta);
        }
        internal bool GetMasterInhibit()
        {
            whUSBCDataBlock sdta = new whUSBCDataBlock();
            whUSBCDataBlock rdta = new whUSBCDataBlock();

            sdta.DataLength = 0;
            sdta.Header = 227;
            lasterr = TalkUSB(sdta, ref rdta);
            if (lasterr != whCashErrors.Ok) return false;
            if (rdta.DataLength < 1) return false;
            return ((rdta.Data[0] & 0x01) == 0);
        }
        #endregion
    }
    #endregion

