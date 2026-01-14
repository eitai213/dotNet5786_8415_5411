namespace Dal;
using System;


internal static class Config
{
    // --- שמות קבצים ---
   
    internal const string s_data_config_xml = "data-config.xml";
    internal const string s_couriers_xml = "couriers.xml";
    internal const string s_orders_xml = "orders.xml";
    // DalXml/Config.cs
    internal const string s_deliverys_xml = "deliverys.xml";


    internal const int startOrderId = 1000;
    internal const int startDeliveryId = 10000;



    internal static int NextOrderId
    {
        get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextOrderId");
        private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextOrderId", value);
    }

    internal static int NextDeliveryId
    {
        get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextDeliveryId");
        private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextDeliveryId", value);
    }


    internal static DateTime Clock
    {

        get => XMLTools.GetConfigDateVal(s_data_config_xml, "Clock");
        set => XMLTools.SetConfigDateVal(s_data_config_xml, "Clock", value);
    }

    internal static int bossId
    {
        get => XMLTools.GetConfigIntVal(s_data_config_xml, "bossId");
        set => XMLTools.SetConfigIntVal(s_data_config_xml, "bossId", value);
    }

    internal static string bossPassword
    {
        get => XMLTools.GetConfigString(s_data_config_xml, "bossPassword");
        set => XMLTools.SetConfigString(s_data_config_xml, "bossPassword", value);
    }

    internal static string? companyAdress
    {
        get => XMLTools.GetConfigNullableStringVal(s_data_config_xml, "companyAdress");
        set => XMLTools.SetConfigNullableStringVal(s_data_config_xml, "companyAdress", value);
    }

    internal static double? Latitude
    {
        get => XMLTools.GetConfigNullableDoubleVal(s_data_config_xml, "Latitude");
        set => XMLTools.SetConfigNullableDoubleVal(s_data_config_xml, "Latitude", value);
    }

    internal static double? Longtitude // (שומר על האיות שלך)
    {
        get => XMLTools.GetConfigNullableDoubleVal(s_data_config_xml, "Longtitude");
        set => XMLTools.SetConfigNullableDoubleVal(s_data_config_xml, "Longtitude", value);
    }

    internal static double? MaxAirDistance
    {
        get => XMLTools.GetConfigNullableDoubleVal(s_data_config_xml, "MaxAirDistance");
        set => XMLTools.SetConfigNullableDoubleVal(s_data_config_xml, "MaxAirDistance", value);
    }

    internal static double AvrageCarSpeed
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvrageCarSpeed");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvrageCarSpeed", value);
    }

    internal static double AvrageMCSpeed
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvrageMCSpeed");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvrageMCSpeed", value);
    }

    internal static double AvrageBCSpeed
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvrageBCSpeed");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvrageBCSpeed", value);
    }

    internal static double AvrageWalkSpeed
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvrageWalkSpeed");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvrageWalkSpeed", value);
    }

    internal static TimeSpan MaxTimeSupllyRange
    {
        get => XMLTools.GetConfigTimeSpanVal(s_data_config_xml, "MaxTimeSupllyRange");
        set => XMLTools.SetConfigTimeSpanVal(s_data_config_xml, "MaxTimeSupllyRange", value);
    }

    internal static TimeSpan RiskRange
    {
        get => XMLTools.GetConfigTimeSpanVal(s_data_config_xml, "RiskRange");
        set => XMLTools.SetConfigTimeSpanVal(s_data_config_xml, "RiskRange", value);
    }

    internal static TimeSpan UnActiveTimeRange
    {
        get => XMLTools.GetConfigTimeSpanVal(s_data_config_xml, "UnActiveTimeRange");
        set => XMLTools.SetConfigTimeSpanVal(s_data_config_xml, "UnActiveTimeRange", value);
    }
    
    internal static void Reset()
    {

        // מזהים רצים
        NextOrderId = startOrderId;       // כותב 1000 ל-XML
        NextDeliveryId = startDeliveryId; // כותב 10000 ל-XML

        // זמן לוגי
        Clock = DateTime.Now;

        // פרטי מנהל
        bossId = 1234;
        bossPassword = "111";

        // כתובת/מיקום חברה
        companyAdress = "המרכז האקדמי לב";
        Latitude = 31.77467922621765;
        Longtitude = 35.19386629387787;
        MaxAirDistance = 500;

        // מהירויות ממוצעות
        AvrageCarSpeed = 50;
        AvrageMCSpeed = 45;
        AvrageBCSpeed = 20;
        AvrageWalkSpeed = 10;

        // טווחי זמן - ברירת מחדל: שנה
        MaxTimeSupllyRange = TimeSpan.FromMinutes(60);
        RiskRange = TimeSpan.FromMinutes(45);
        UnActiveTimeRange = TimeSpan.FromDays(365);
    }
}