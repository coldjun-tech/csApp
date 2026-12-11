using System;
using System.Collections.Generic;

using System.Data;
using System.IO;
//using System.Windows.Forms;
using System.Linq;
using System.Reflection;

using MySqlConnector;
using Newtonsoft.Json;

namespace cnData
{
    public class TDataParam
    {
        public string ParamName { get; set; }
        public MySqlDbType ParamType { get; set; }
        public object ParamValue { get; set; }

        public TDataParam(string asParamName, MySqlDbType aParamType, object aParamValue)
        {
            ParamName = asParamName;
            ParamType = aParamType;
            ParamValue = aParamValue;
        }

        ~TDataParam()
        {
            //
        }
    }

    public sealed class TDataResult
    {
        public bool IsError { get; set; }
        public string ResultValue { get; set; } = string.Empty;
        public DataTable TableData { get; set; }
    }

    public static class TDataMySql
    {
        public static string _CONN_STR = "server=127.0.0.1;user=root;database=mirim_ppt_db;port=3306;password=1122qqww;allow user variables=true;Convert Zero Datetime=true;";

        static TDataMySql()
        {
            //
        }

        public static DataTable GetDataTable(string asQuery, params TDataParam[] aParams)
        {
            DataTable datResult = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(TDataMySql._CONN_STR))
            using (MySqlCommand cmd = new MySqlCommand())
            {
                try
                {
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 60;
                    cmd.CommandType = CommandType.Text;

                    foreach (TDataParam vParam in aParams)
                    {
                        cmd.Parameters.Add(vParam.ParamName, vParam.ParamType).Value = vParam.ParamValue;
                    }
                    cmd.CommandText = asQuery;

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(datResult);
                    }

                    // return new ResultData
                    // {
                    //     TableData = TDataMySql.GetDataTable(query, parameters)
                    // };

                    // if (datResult.Rows.Count == 0)
                    // {
                    //     throw new Exception("조건에 만족하는 데이터가 없습니다.");
                    // }
                }
                catch (Exception ex)
                {
                    // return new TDataResult
                    // {
                    //     IsError = true,
                    //     ResultValue = ex.Message
                    // };
                    //throw;
                }
            }

            return datResult;
        }

        // 개선점
        /*
        public static bool TryGetDataTable(
    string query, out DataTable result, out string errorMessage)
{
    try
    {
        result = GetDataTable(query);
        errorMessage = string.Empty;
        return true;
    }
    catch (Exception ex)
    {
        result = null;
        errorMessage = ex.Message;
        return false;
    }
}
        */

        // 파라미터를 List 로 입력할때만 호출됨
        // public static DataTable GetDataTable(string asQuery, List<TDataParam> aParams)
        // {
        //     DataTable datResult = new DataTable();

        //     using (MySqlConnection conn = new MySqlConnection(TDataMySql._CONN_STR))
        //     using (MySqlCommand cmd = new MySqlCommand())
        //     {
        //         try
        //         {
        //             cmd.Connection = conn;
        //             cmd.CommandTimeout = 60;
        //             cmd.CommandType = CommandType.Text;

        //             // aParams가 null인지 안전하게 확인
        //             if (aParams != null && aParams.Count > 0)
        //             {
        //                 bool isFirst = true;

        //                 foreach (TDataParam vParam in aParams)
        //                 {
        //                     if (isFirst)
        //                     {
        //                         asQuery += $" WHERE {vParam.ParamName} = @{vParam.ParamName}";
        //                         isFirst = false;
        //                     }
        //                     else
        //                     {
        //                         asQuery += $" AND {vParam.ParamName} = @{vParam.ParamName}";
        //                     }
        //                     cmd.Parameters.Add("@" + vParam.ParamName, vParam.ParamType).Value = vParam.ParamValue;
        //                 }
        //             }
        //             cmd.CommandText = asQuery;

        //             using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
        //             {
        //                 adapter.Fill(datResult);
        //             }

        //             if (datResult.Rows.Count == 0)
        //             {
        //                 throw new Exception("조건에 만족하는 데이터가 없습니다.");
        //             }
        //         }
        //         catch (Exception ex)
        //         {
        //             throw;
        //         }
        //     }

        //     return datResult;
        // }

        public static DataRow GetDataRow(string asQuery, params string[] args)
        {
            DataTable dataResult = new DataTable();
            MySqlConnection conGetData = null;

            try
            {
                conGetData = new MySqlConnection(TDataMySql._CONN_STR);
                MySqlCommand cmdGetData = new MySqlCommand();
                cmdGetData.Connection = conGetData;
                cmdGetData.CommandTimeout = 60 * 30;
                cmdGetData.CommandType = CommandType.Text;
                cmdGetData.CommandText = asQuery;

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmdGetData);
                //adapter.SelectCommand = new MySqlCommand(asQuery, conn);
                DataSet dsData = new DataSet();
                adapter.Fill(dsData);
                if (dsData.Tables.Count < 1)
                {
                    dataResult = null;
                    throw new Exception("조건에 만족하는 데이터가 없습니다.");
                }
                else
                {
                    dataResult = dsData.Tables[0];
                }
                conGetData.Close();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                if (conGetData != null)
                {
                    conGetData.Close();
                }
                //throw;
            }
            if (dataResult.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                return dataResult.Rows[0];
            }
        }

        // 트랜젝션을 사용하는 경우
        public static void SetDataCommand(MySqlConnection aConn, string asQuery, params TDataParam[] aParams)
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                try
                {
                    cmd.Connection = aConn;
                    cmd.CommandTimeout = 60;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = asQuery;

                    foreach (TDataParam vParam in aParams)
                    {
                        cmd.Parameters.Add(vParam.ParamName, vParam.ParamType).Value = vParam.ParamValue;
                    }

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        public static void SetDataCommand(string asQuery, params TDataParam[] aParams)
        {
            using (MySqlConnection conn = new MySqlConnection(TDataMySql._CONN_STR))
            using (MySqlCommand cmd = new MySqlCommand())
            {
                try
                {
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 60; // 30분
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = asQuery;

                    foreach (TDataParam vParam in aParams)
                    {
                        cmd.Parameters.Add(vParam.ParamName, vParam.ParamType).Value = vParam.ParamValue;
                    }
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        public static void SetDataCommand(string asQuery, List<TDataParam> aParams)
        {
            using (MySqlConnection conn = new MySqlConnection(TDataMySql._CONN_STR))
            using (MySqlCommand cmd = new MySqlCommand())
            {
                try
                {
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 60;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = asQuery;

                    foreach (TDataParam vParam in aParams)
                    {
                        cmd.Parameters.Add(vParam.ParamName, vParam.ParamType).Value = vParam.ParamValue;
                    }

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        //var data = new { Title = "C# Guide", Version = 12.0 };
        //GenericInspector.Dump(data);
        // <T>를 사용하여 타입 안정성을 확보합니다.
        public static void SetDataCommand<T>(string asTableName, T aDataVal)
        {
            if (aDataVal == null) return;

            using (MySqlConnection conn = new MySqlConnection(TDataMySql._CONN_STR))
            using (MySqlCommand cmd = new MySqlCommand())
            {
                try
                {
                    PropertyInfo[] props = typeof(T).GetProperties();

                    string sColumns = string.Join(", ", props.Select(p => p.Name));
                    string sParams = string.Join(", ", props.Select(p => "@" + p.Name));
                    string autoQuery = $"INSERT INTO {asTableName} ({sColumns}) VALUES ({sParams})";

                    cmd.Connection = conn;
                    cmd.CommandTimeout = 60;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = autoQuery;

                    foreach (PropertyInfo prop in props)
                    {
                        string paramName = "@" + prop.Name;
                        object paramValue = prop.GetValue(aDataVal) ?? DBNull.Value;

                        cmd.Parameters.AddWithValue(paramName, paramValue);
                    }

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        public static string GetNextItemCodeStr()
        {
            string sResult = "";
            MySqlConnection conn = new MySqlConnection(TDataMySql._CONN_STR);
            MySqlCommand cmd = new MySqlCommand();
            try
            {
                cmd.Connection = conn;
                cmd.CommandTimeout = 60 * 30;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT (MAX(ItemCode) + 1) AS ItemCode FROM tb_item_code WHERE ItemCode > '0900';";

                conn.Open();

                object scarValue = cmd.ExecuteScalar();
                sResult = scarValue.ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }
            return sResult;
        }

        public static int GetSeqNo(string asOrderNo)
        {
            int iResult = -1;
            MySqlConnection conn = new MySqlConnection(TDataMySql._CONN_STR);
            MySqlCommand cmd = new MySqlCommand();
            try
            {
                cmd.Connection = conn;
                cmd.CommandTimeout = 60 * 30;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = $"SELECT MAX(OrderSeq) AS OrderSeq FROM tb_insp_data WHERE OrderNo = '{asOrderNo}';";

                conn.Open();

                object scarValue = cmd.ExecuteScalar();
                iResult = Convert.ToInt32(scarValue);

                conn.Close();
            }
            catch (Exception ex)
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }
            return iResult;
        }

        public static bool CompareMD5Str(string asPlainStr, string asEncryptedStr)
        {
            MySqlConnection con = new MySqlConnection(TDataMySql._CONN_STR);
            MySqlCommand cmd = new MySqlCommand();

            try
            {
                cmd.Connection = con;
                cmd.CommandTimeout = 60;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT IF (MD5('" + asPlainStr + "') = '" + asEncryptedStr + "', 'Y', 'N') AS comp_result;";

                con.Open();

                object scarValue = cmd.ExecuteScalar();
                scarValue = cmd.ExecuteScalar();
                return (scarValue.ToString() == "Y");

                con.Close();
            }
            catch (Exception ex)
            {
                return false;
                if (con != null)
                {
                    con.Close();
                }
            }

        }

        public static string GetMD5Str(string asPlainStr)
        {
            string sResult = "";
            MySqlConnection conn = new MySqlConnection(TDataMySql._CONN_STR);
            MySqlCommand cmd = new MySqlCommand();
            try
            {
                cmd.Connection = conn;
                cmd.CommandTimeout = 60;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT MD5('" + asPlainStr + "');";

                conn.Open();

                object scarValue = cmd.ExecuteScalar();
                sResult = scarValue.ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }
            return sResult;
        }

        public static string DataToJsonStr(Dictionary<string, int> aDicData)
        {
            return JsonConvert.SerializeObject(aDicData, Formatting.Indented);
            //JsonSerializer.Deserialize<Dictionary<string, object>>(jsonString);
            //string jsonString = System.Text.Json.JsonSerializer.Serialize(myDictionary);
        }

    } // class TDataMySql
}