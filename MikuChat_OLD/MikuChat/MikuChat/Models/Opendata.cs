using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MikuChat.Models
{
    public class OpenData_CreditCard
    {
        public string BankName { get; set; } //機構名稱
        public string CardCount { get; set; } //流通卡數
        public string CardValid { get; set; } //有效卡數
        public string CardIssue { get; set; } //當月發卡數
        public string CardStop { get; set; } //當月停卡數
        public string TotolPrin1Amt { get; set; } //循環信用餘額
        public string TotolUnpaidAmt { get; set; } //未到期分期付款餘額
        public string MonthBalAmt { get; set; } //當月簽帳金額
        public string MonthCashAmt { get; set; } //當月預借現金金額
        //public string __invalid_name__逾期三個月以上帳款占應收帳款餘額(含催收款)之比率(%) { get; set; }
        //public string __invalid_name__逾期六個月以上帳款占應收帳款餘額(含催收款)之比率(%) { get; set; }
        //public string __invalid_name__備抵呆帳提足率(%) { get; set; }
        //public string __invalid_name__當月轉銷呆帳金額 { get; set; }
        //public string __invalid_name__當年度轉銷呆帳金額累計至資料月份 { get; set; }
    }

}