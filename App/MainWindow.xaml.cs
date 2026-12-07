using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows;

namespace App
{
    public partial class MainWindow : Window
    {
        private readonly string _connStr =
            @"Server=localhost;Database=Curswork_BD;Trusted_Connection=True;TrustServerCertificate=True;";

        private decimal _lastCalculatedValue;

        public MainWindow()
        {
            InitializeComponent();
            LoadAllData();
        }

        private void LoadAllData()
        {
            try
            {
                const string vehiclesSql = @"
            SELECT v.vehicle_id AS [ID],
                   b.brand_name AS [Марка],
                   m.model_name AS [Модель],
                   v.vin_code AS [VIN-код],
                   v.manufacture_year AS [Рік випуску],
                   v.mileage AS [Пробіг (км)],
                   v.technical_condition AS [Технічний стан]
            FROM dbo.vehicles v
            JOIN dbo.car_models m ON v.car_model_id = m.car_model_id
            JOIN dbo.brands b ON m.brand_id = b.brand_id";

                GridVehicles.ItemsSource = ExecuteSelect(vehiclesSql).DefaultView;
                GridValuations.ItemsSource = ExecuteSelect("SELECT * FROM dbo.valuations").DefaultView;
                GridSales.ItemsSource = ExecuteSelect("SELECT * FROM dbo.sales").DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message, "Помилка БД");
            }
        }

        private DataTable ExecuteSelect(string sql, params SqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAllData();
            TxtStatus.Text = "Дані оновлено з БД Curswork_BD.";
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
{
    string query = "%" + TxtSearch.Text.Trim() + "%";
    const string sql = @"
        SELECT v.vehicle_id AS [ID],
               b.brand_name AS [Марка],
               m.model_name AS [Модель],
               v.vin_code AS [VIN-код],
               v.manufacture_year AS [Рік випуску],
               v.mileage AS [Пробіг (км)],
               v.technical_condition AS [Технічний стан]
        FROM dbo.vehicles v
        JOIN dbo.car_models m ON v.car_model_id = m.car_model_id
        JOIN dbo.brands b ON m.brand_id = b.brand_id
        WHERE b.brand_name LIKE @q OR m.model_name LIKE @q OR v.vin_code LIKE @q";

    GridVehicles.ItemsSource = ExecuteSelect(sql, new SqlParameter("@q", query)).DefaultView;
}

        private void BtnCalc_Click(object sender, RoutedEventArgs e)
        {
            decimal basePrice = decimal.Parse(TxtBasePrice.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
            int age = int.Parse(TxtAgeYears.Text);
            decimal mileage = decimal.Parse(TxtMileage.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
            decimal coef = decimal.Parse(TxtConditionCoef.Text.Replace(',', '.'), CultureInfo.InvariantCulture);

            decimal ageFactor = Math.Max(0.30m, 1.0m - age * 0.06m);
            decimal mileageFactor = Math.Max(0.40m, 1.0m - (mileage / 1000m) * 0.8m);
            _lastCalculatedValue = Math.Round(basePrice * ageFactor * mileageFactor * coef, 2);

            LblCalculatedPrice.Text = string.Format("Оціночна вартість: {0:N2} $", _lastCalculatedValue);
        }

        private void BtnSaveValuation_Click(object sender, RoutedEventArgs e)
        {
            int vehicleId = int.Parse(TxtVehicleId.Text);
            const string sql = @"INSERT INTO dbo.valuations (vehicle_id, appraiser_id, valuation_date, estimated_value, comments)
                         VALUES (@vid, 1, GETDATE(), @val, N'Оцінка через ІС')";

            using (SqlConnection conn = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@vid", vehicleId);
                cmd.Parameters.AddWithValue("@val", _lastCalculatedValue);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadAllData();
            TxtStatus.Text = string.Format("Оцінку {0:N2} $ збережено для авто ID={1}.", _lastCalculatedValue, vehicleId);
        }

        private void BtnRegisterSale_Click(object sender, RoutedEventArgs e)
        {
            int vehicleId = int.Parse(TxtSaleVehicleId.Text);
            int buyerId = int.Parse(TxtClientId.Text);
            decimal finalPrice = decimal.Parse(TxtFinalPrice.Text.Replace(',', '.'), CultureInfo.InvariantCulture);

            const string sql = @"INSERT INTO dbo.sales (vehicle_id, seller_id, buyer_id, manager_id, sale_date, final_price)
                         VALUES (@vid, 1, @bid, 3, GETDATE(), @price)";

            using (SqlConnection conn = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@vid", vehicleId);
                cmd.Parameters.AddWithValue("@bid", buyerId);
                cmd.Parameters.AddWithValue("@price", finalPrice);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadAllData();
            TxtStatus.Text = string.Format("Продаж авто ID={0} успішно зареєстровано.", vehicleId);
        }
    }
}