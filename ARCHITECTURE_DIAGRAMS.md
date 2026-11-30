# RetiAMM Architecture Diagrams

## System Architecture Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                   RETIAMM APPLICATION                           │
│                  (Windows Desktop - WPF)                        │
└─────────────────────────────────────────────────────────────────┘
              │
              ├─────────────────────────────────────────────────────┐
              │                                                     │
     ┌────────┴─────────────────────────────────────────────────┐  │
     │         USER INTERFACE LAYER (WPF/XAML)                 │  │
     │         RETIAMM Project                                 │  │
     ├────────────────────────────────────────────────────────┤  │
     │                                                         │  │
     │  Windows:                    User Controls:            │  │
     │  ├─ LoginWindow             ├─ DeviceConnectorUC      │  │
     │  ├─ MainWindow              ├─ DeviceActivityUC       │  │
     │  ├─ WorkOrderPerformWindow  ├─ LoginStatusUC          │  │
     │  ├─ ConfigurationWindow     └─ Various Custom UI      │  │
     │  └─ TSMActivationWindow                               │  │
     │                                                         │  │
     │  ▼ Data Binding (XAML) ▼                              │  │
     │                                                         │  │
     │  ViewModels:                                           │  │
     │  ├─ LoginViewModel                                     │  │
     │  ├─ DeviceConnectorViewModel                           │  │
     │  ├─ WorkOrderPerformViewModel                          │  │
     │  ├─ ConfigurationViewModel                             │  │
     │  └─ All inherit from RETIAMMViewModelBase              │  │
     │                                                         │  │
     └────────┬────────────────────────────────────────────────┘  │
              │                                                    │
              │ (Calls Services)                                  │
              │                                                    │
     ┌────────┴─────────────────────────────────────────────────┐  │
     │     BUSINESS LOGIC LAYER                                │  │
     │     RETIAMM.BL Project                                 │  │
     ├────────────────────────────────────────────────────────┤  │
     │                                                         │  │
     │  Security:                   Devices:                  │  │
     │  ├─ AuthenticationService    ├─ DeviceService         │  │
     │  ├─ SecurityHelper           ├─ DeviceFactory         │  │
     │  └─ PermissionValidator      └─ Protocol Handlers     │  │
     │                                                         │  │
     │  WorkOrder:                  Domain:                   │  │
     │  ├─ WorkOrderService         ├─ UserAccount (Entity)  │  │
     │  ├─ WorkOrderExecutor        ├─ DeviceInfo (Entity)   │  │
     │  └─ StepProcessor            └─ Permission (Entity)   │  │
     │                                                         │  │
     │  Common Services:                                      │  │
     │  ├─ ValidationService                                  │  │
     │  ├─ ImportExportService                                │  │
     │  └─ ConfigurationService                               │  │
     │                                                         │  │
     └────────┬────────────────────────────────────────────────┘  │
              │                                                    │
              │ (Uses Connections & DB)                           │
              │                                                    │
              ├──────────────────────────────────────────────────┐│
              │                                                  ││
     ┌────────┴────────────────────────────────┐               ││
     │  COMMUNICATION LAYER                    │               ││
     │  RETIAMM.Comm* Projects                │               ││
     ├────────────────────────────────────────┤               ││
     │                                        │               ││
     │  IDeviceConnection Interface           │               ││
     │           │                            │               ││
     │      ┌────┼────┬────────┬───────┐     │               ││
     │      │    │    │        │       │     │               ││
     │    DLMS  IEC21 Enigma Modbus  CTR    │               ││
     │      │    │    │        │       │     │               ││
     │  Protocol implementations             │               ││
     │  ├─ SendCommand()                     │               ││
     │  ├─ ReceiveResponse()                 │               ││
     │  └─ HandleError()                     │               ││
     │                                        │               ││
     └────────┬────────────────────────────────┘               ││
              │                                                 ││
              │ (Sends/Receives)                                ││
              │                                                 ││
              ▼                                                 ││
     ┌────────────────────────────────────────┐                ││
     │     PHYSICAL DEVICES                   │                ││
     ├────────────────────────────────────────┤                ││
     │                                        │                ││
     │  ├─ Smart Meters (DLMS)                │                ││
     │  ├─ Data Loggers (Various)             │                ││
     │  ├─ Gateways (IEC21/Modbus)            │                ││
     │  └─ Other Devices                      │                ││
     │                                        │                ││
     └────────────────────────────────────────┘                ││
              │                                                 ││
              └─────────────────────────────────────────────────┘│
                        │                                        │
                        │ (Stores/Retrieves)                     │
                        │                                        │
     ┌──────────────────┴───────────────────────────────────────┐ │
     │  DATA PERSISTENCE LAYER                                 │ │
     │  RETIAMM.BL/DBSchema (Entity Framework)                │ │
     ├────────────────────────────────────────────────────────┤ │
     │                                                        │ │
     │  SQLite Database (Local):                             │ │
     │  ├─ UserAccount Table          DB Access             │ │
     │  ├─ AZI Table (Organizations)  ├─ UserAccountDB      │ │
     │  ├─ Device Table               ├─ DeviceDB           │ │
     │  ├─ WorkOrder Table            ├─ WorkOrderDB        │ │
     │  ├─ Register/Readings          ├─ ReadingDB          │ │
     │  └─ Settings/Config            └─ ConfigDB           │ │
     │                                                        │ │
     │  File-Based Storage:                                  │ │
     │  ├─ XML Import/Export                                 │ │
     │  ├─ Configuration Files                               │ │
     │  └─ Logs & Diagnostics                                │ │
     │                                                        │ │
     └────────────────────────────────────────────────────────┘ │
              │                                                  │
└─────────────┼──────────────────────────────────────────────────┘
              │
      Other Assemblies:
      ├─ RETIAMM.MVVM (MVVM Framework)
      ├─ RETIAMM.Common (Extensions, Helpers)
      ├─ RETIAMM.Contracts (Interfaces)
      ├─ RETIAMM.Resources (Icons, Strings)
      └─ RETIAMM.Comm (Protocol Implementations)
```

---

## Vertical Slice: LOGIN PROCESS

```
┌──────────────────────────────────────────────────────────────┐
│                        USER                                   │
│              Enters username & password                       │
│              Selects organization (AZI)                       │
└──────────────────────┬───────────────────────────────────────┘
                       │ Clicks "Login"
                       ▼
┌──────────────────────────────────────────────────────────────┐
│  PRESENTATION LAYER: LoginWindow.xaml                         │
│  ┌────────────────────────────────────────────────────────┐  │
│  │ <TextBox Text="{Binding Username.Value}" />            │  │
│  │ <PasswordBox Password="{Binding Password.Value}" />    │  │
│  │ <ComboBox ItemsSource="{Binding AZIItems}"            │  │
│  │           SelectedItem="{Binding SelectedAZI.Value}" />│  │
│  │ <Button Command="{Binding LoginCommand}" />            │  │
│  └────────────────────────────────────────────────────────┘  │
│                       │ Data Binding & Command Invoke
│                       ▼
│  VIEWMODEL LAYER: LoginViewModel                             │
│  ┌────────────────────────────────────────────────────────┐  │
│  │ public class LoginViewModel                             │  │
│  │   : RETIAMMViewModelBase                               │  │
│  │ {                                                        │  │
│  │   public RETIAMMValueInfo<string> Username { get; }    │  │
│  │   public RETIAMMValueInfo<string> Password { get; }    │  │
│  │   public RETIAMMValueInfo<AZI> SelectedAZI { get; }    │  │
│  │   public RelayCommand LoginCommand { get; }            │  │
│  │                                                         │  │
│  │   private void ExecuteLogin()                          │  │
│  │   {                                                    │  │
│  │       // 1. Validate input                            │  │
│  │       if (!Validate()) return;                         │  │
│  │                                                         │  │
│  │       // 2. Call authentication service               │  │
│  │       var result = AuthService                         │  │
│  │           .AuthenticateUser(                           │  │
│  │               Username.Value,                          │  │
│  │               Password.Value,                          │  │
│  │               SelectedAZI.Value.IDN                    │  │
│  │           );                                           │  │
│  │                                                         │  │
│  │       if (result.Success)                              │  │
│  │       {                                                 │  │
│  │           // 3. Set global context                    │  │
│  │           App.UserContext                             │  │
│  │               .SetUserInfo(result.User);              │  │
│  │                                                         │  │
│  │           // 4. Navigate to main window               │  │
│  │           MainWindow main = new MainWindow();          │  │
│  │           main.Show();                                 │  │
│  │           Window.Close();                              │  │
│  │       }                                                 │  │
│  │   }                                                     │  │
│  │ }                                                        │  │
│  └────────────────────────────────────────────────────────┘  │
│                       │ Service Call
└───────────────────────┼──────────────────────────────────────┘
                        ▼
┌──────────────────────────────────────────────────────────────┐
│  BUSINESS LOGIC LAYER: AuthenticationService                 │
│  ┌────────────────────────────────────────────────────────┐  │
│  │ public class AuthenticationService                      │  │
│  │ {                                                       │  │
│  │   public AuthResult AuthenticateUser(                  │  │
│  │       string username,                                 │  │
│  │       string password,                                 │  │
│  │       int organizationId)                              │  │
│  │   {                                                    │  │
│  │       // Call Data Layer                              │  │
│  │       UserAccount user =                              │  │
│  │           UserAccountDB.LoadBy(username);             │  │
│  │                                                         │  │
│  │       if (user == null)                                │  │
│  │           return new AuthResult                        │  │
│  │           { Success = false, Error = "Not Found" };    │  │
│  │                                                         │  │
│  │       // Verify password                              │  │
│  │       string decrypted =                               │  │
│  │           SecurityHelper.Decrypt(                      │  │
│  │               user.EncryptedPassword);                 │  │
│  │                                                         │  │
│  │       if (decrypted != password)                       │  │
│  │           return new AuthResult                        │  │
│  │           { Success = false, Error = "Invalid pwd" };  │  │
│  │                                                         │  │
│  │       // Check permissions                            │  │
│  │       if (!user.HasPermission(organizationId))         │  │
│  │           return new AuthResult                        │  │
│  │           { Success = false, Error = "No access" };    │  │
│  │                                                         │  │
│  │       // Success                                       │  │
│  │       return new AuthResult                            │  │
│  │       {                                                │  │
│  │           Success = true,                              │  │
│  │           User = user,                                 │  │
│  │           Token = GenerateToken(user, organizationId) │  │
│  │       };                                               │  │
│  │   }                                                     │  │
│  │                                                         │  │
│  │   private UserToken GenerateToken(                     │  │
│  │       UserAccount user, int orgId)                     │  │
│  │   {                                                    │  │
│  │       return new UserToken                             │  │
│  │       {                                                │  │
│  │           UserId = user.KOP,                           │  │
│  │           Username = user.USN,                         │  │
│  │           Organization = orgId,                        │  │
│  │           CreatedAt = DateTime.UtcNow,                 │  │
│  │           ExpiresAt = DateTime.UtcNow                  │  │
│  │               .AddHours(8),                            │  │
│  │           Permissions = user                           │  │
│  │               .GetPermissions(orgId)                   │  │
│  │       };                                               │  │
│  │   }                                                     │  │
│  │ }                                                        │  │
│  └────────────────────────────────────────────────────────┘  │
│                       │ DB Query
└───────────────────────┼──────────────────────────────────────┘
                        ▼
┌──────────────────────────────────────────────────────────────┐
│  DATA ACCESS LAYER: UserAccountDB                            │
│  ┌────────────────────────────────────────────────────────┐  │
│  │ public static class UserAccountDB                      │  │
│  │ {                                                       │  │
│  │   public static UserAccount LoadBy(string username)    │  │
│  │   {                                                    │  │
│  │       using (var ctx = new RETIAMM_DBEntities())      │  │
│  │       {                                                │  │
│  │           return ctx.UserAccounts                      │  │
│  │               .FirstOrDefault(                         │  │
│  │                   u => u.USN == username               │  │
│  │               );                                        │  │
│  │       }                                                 │  │
│  │   }                                                     │  │
│  │ }                                                        │  │
│  └────────────────────────────────────────────────────────┘  │
│                       │ SQL Query
└───────────────────────┼──────────────────────────────────────┘
                        ▼
┌──────────────────────────────────────────────────────────────┐
│  DATABASE: SQLite RETIAMM_DB.sqlite                          │
│  ┌────────────────────────────────────────────────────────┐  │
│  │ UserAccount Table:                                     │  │
│  │ ┌─────┬───────────┬──────────────┬─────┬──────┐       │  │
│  │ │KOP  │ USN       │ EncPassword  │IDN  │ Role │       │  │
│  │ ├─────┼───────────┼──────────────┼─────┼──────┤       │  │
│  │ │ 1   │ john      │ [encrypted]  │ 1   │Admin │       │  │
│  │ │ 2   │ jane      │ [encrypted]  │ 1   │User  │       │  │
│  │ │ 3   │ operator1 │ [encrypted]  │ 2   │Op    │       │  │
│  │ └─────┴───────────┴──────────────┴─────┴──────┘       │  │
│  │                                                         │  │
│  │ Query returns: UserAccount(KOP=1, USN="john", ...)    │  │
│  └────────────────────────────────────────────────────────┘  │
│                       │ Result
└───────────────────────┼──────────────────────────────────────┘
                        ▼
┌──────────────────────────────────────────────────────────────┐
│  GLOBAL STATE: App.UserContext                               │
│  ┌────────────────────────────────────────────────────────┐  │
│  │ public class UserContext                               │  │
│  │ {                                                       │  │
│  │   public static int KOP { get; set; }    // = 1       │  │
│  │   public static string USN { get; set; } // = "john"  │  │
│  │   public static int IDN { get; set; }    // = 1       │  │
│  │   public static UserToken Token { get; set; }         │  │
│  │ }                                                       │  │
│  │                                                         │  │
│  │ Now accessible throughout entire app:                 │  │
│  │ - Other ViewModels                                    │  │
│  │ - Services                                            │  │
│  │ - Permission checks                                   │  │
│  └────────────────────────────────────────────────────────┘  │
│                       │ Success
└───────────────────────┼──────────────────────────────────────┘
                        ▼
┌──────────────────────────────────────────────────────────────┐
│  PRESENTATION: MainWindow                                    │
│  └──────────────────────────────────────────────────────────┘
│  User is now authenticated and main screen displays
│  All UI now can access App.UserContext.USN, etc.
└──────────────────────────────────────────────────────────────┘
```

---

## Vertical Slice: DEVICE COMMUNICATION

```
┌─────────────────────────────────────┐
│  USER ACTION                        │
│  Clicks "Read Meter Value"          │
└────────────┬────────────────────────┘
             │
             ▼
┌─────────────────────────────────────────────────────┐
│  UI: MeterView.xaml                                 │
│  <Button Command="{Binding ReadValueCommand}" />    │
│  <TextBlock Text="{Binding MeterValue.Value}" />    │
└────────────┬────────────────────────────────────────┘
             │ ICommand
             ▼
┌──────────────────────────────────────────────────────┐
│  VIEWMODEL: MeterViewModel                           │
│  ┌──────────────────────────────────────────────┐   │
│  │ public RelayCommand ReadValueCommand         │   │
│  │ {                                            │   │
│  │   IsLoading.SetValue(true);                  │   │
│  │   await MeterService                         │   │
│  │       .ReadMeterValueAsync(DeviceId)         │   │
│  │   IsLoading.SetValue(false);                 │   │
│  │ }                                             │   │
│  └──────────────────────────────────────────────┘   │
└────────────┬────────────────────────────────────────┘
             │ Service Call
             ▼
┌──────────────────────────────────────────────────────┐
│  BUSINESS LOGIC: MeterService                        │
│  ┌──────────────────────────────────────────────┐   │
│  │ public async Task<decimal>                   │   │
│  │   ReadMeterValueAsync(int deviceId)          │   │
│  │ {                                            │   │
│  │   var device = DeviceFactory                 │   │
│  │       .GetDevice(deviceId);                  │   │
│  │   var response = await device                │   │
│  │       .SendCommandAsync(                     │   │
│  │           new ReadCommand(register: 1)      │   │
│  │       );                                      │   │
│  │   return response.Value;                     │   │
│  │ }                                             │   │
│  └──────────────────────────────────────────────┘   │
└────────────┬────────────────────────────────────────┘
             │ Device Command
             ▼
┌──────────────────────────────────────────────────────┐
│  FACTORY: DeviceFactory                              │
│  ┌──────────────────────────────────────────────┐   │
│  │ var device = DeviceFactory                   │   │
│  │   .GetDevice(deviceId);                      │   │
│  │                                              │   │
│  │ // Gets device info from cache/DB            │   │
│  │ // Determines protocol from device config    │   │
│  │ // Returns appropriate connection:           │   │
│  │ //   - IDeviceConnection (interface)         │   │
│  │ //   - DLMSConnection (impl)                 │   │
│  │ //   - EnigmaConnection (impl)               │   │
│  │ //   - IEC21Connection (impl)                │   │
│  └──────────────────────────────────────────────┘   │
└────────────┬────────────────────────────────────────┘
             │ Get Connection
             ▼
┌──────────────────────────────────────────────────────┐
│  COMMUNICATION: DLMSConnection : IDeviceConnection   │
│  ┌──────────────────────────────────────────────┐   │
│  │ public async Task<ReadResponse>              │   │
│  │   SendCommandAsync(ReadCommand cmd)          │   │
│  │ {                                            │   │
│  │   // 1. Build DLMS request                   │   │
│  │   byte[] dlmsReq = DLMSProtocol              │   │
│  │       .EncodeReadCommand(cmd);               │   │
│  │   // = [0xAB, 0x01, 0x00, ...]              │   │
│  │                                              │   │
│  │   // 2. Send to device                       │   │
│  │   byte[] dlmsResp = await _client            │   │
│  │       .SendAsync(dlmsReq, timeout: 5000);    │   │
│  │   // = [0x0F, 0x01, 0x00, 0x7B, ...]        │   │
│  │                                              │   │
│  │   // 3. Parse response                       │   │
│  │   return DLMSProtocol                        │   │
│  │       .DecodeReadResponse(dlmsResp);         │   │
│  │   // = ReadResponse(Value: 123)              │   │
│  │ }                                             │   │
│  └──────────────────────────────────────────────┘   │
└────────────┬────────────────────────────────────────┘
             │ DLMS Bytes
             ▼
┌──────────────────────────────────────────────────────┐
│  NETWORK                                             │
│  IP: 192.168.1.100, Port: 4059 (DLMS)               │
│  User Datagram sent ↔ Response received              │
└────────────┬────────────────────────────────────────┘
             │ Device Response
             ▼
┌──────────────────────────────────────────────────────┐
│  PHYSICAL DEVICE: Smart Meter                        │
│  - Device Address: 192.168.1.100                     │
│  - Protocol: DLMS                                    │
│  - Register 1: Active Energy (kWh)                   │
│  - Current Value: 123.45                             │
└────────────┬────────────────────────────────────────┘
             │ Response Frame
             ▼
┌──────────────────────────────────────────────────────┐
│  PARSE: DLMSConnection                               │
│  ┌──────────────────────────────────────────────┐   │
│  │ DecodeReadResponse([0x0F, 0x01, 0x00, ...])  │   │
│  │ → ReadResponse { Value = 123.45m }           │   │
│  └──────────────────────────────────────────────┘   │
└────────────┬────────────────────────────────────────┘
             │ Parsed Value
             ▼
┌──────────────────────────────────────────────────────┐
│  RETURN: MeterService                                │
│  ┌──────────────────────────────────────────────┐   │
│  │ return response.Value;  // = 123.45m         │   │
│  └──────────────────────────────────────────────┘   │
└────────────┬────────────────────────────────────────┘
             │ Decimal Value
             ▼
┌──────────────────────────────────────────────────────┐
│  VIEWMODEL: Update UI Property                       │
│  ┌──────────────────────────────────────────────┐   │
│  │ MeterValue.SetValue(123.45m);                │   │
│  │ // Triggers: ValueChanged event              │   │
│  │ // Triggers: INotifyPropertyChanged          │   │
│  └──────────────────────────────────────────────┘   │
└────────────┬────────────────────────────────────────┘
             │ PropertyChanged
             ▼
┌──────────────────────────────────────────────────────┐
│  DATA LAYER: Persist Reading                         │
│  ┌──────────────────────────────────────────────┐   │
│  │ ReadingDB.Save(new Reading                   │   │
│  │ {                                            │   │
│  │   DeviceId = 1,                              │   │
│  │   RegisterId = 1,                            │   │
│  │   Value = 123.45m,                           │   │
│  │   ReadTime = DateTime.Now,                   │   │
│  │   Quality = Good                             │   │
│  │ });                                          │   │
│  └──────────────────────────────────────────────┘   │
└────────────┬────────────────────────────────────────┘
             │ Save
             ▼
┌──────────────────────────────────────────────────────┐
│  DATABASE: Readings Table                            │
│  ┌──────────────────────────────────────────────┐   │
│  │ INSERT INTO Readings                         │   │
│  │ VALUES (Id=101, DeviceId=1, Value=123.45,   │   │
│  │         Time=2024-06-04 14:32:15)            │   │
│  └──────────────────────────────────────────────┘   │
└────────────┬────────────────────────────────────────┘
             │ Binding Update
             ▼
┌──────────────────────────────────────────────────────┐
│  UI: MeterView.xaml UPDATED                          │
│  ┌──────────────────────────────────────────────┐   │
│  │ <TextBlock Text="123.45" />                  │   │
│  │                                              │   │
│  │ USER SEES RESULT:                            │   │
│  │ ┌────────────────────────────────────────┐   │   │
│  │ │ Meter Value: 123.45 kWh                │   │   │
│  │ │ Last Read: 2024-06-04 14:32:15         │   │   │
│  │ │ Status: ✓ OK                           │   │   │
│  │ └────────────────────────────────────────┘   │   │
│  └──────────────────────────────────────────────┘   │
└──────────────────────────────────────────────────────┘
```

---

## Protocol Abstraction Layer

```
                    IDeviceConnection Interface
                            │
          ┌─────────────────┼─────────────────┐
          │                 │                 │
          ▼                 ▼                 ▼
       DLMS          IEC21               Enigma
     Connection      Connection          Connection
          │                 │                 │
          │        ┌────────┴────────┐        │
          │        │                 │        │
      Modbus    CTR Connection      [others]
   Connection        │
          │          │
          └──────────┼──────────────────┐
                     │                  │
                  Protocol-Specific Implementation
                     │
            Device sends/receives
                   bytes on wire
```

---

## Dependency Injection Pattern (Partial)

```
Constructor Injection:
┌────────────────────────────┐
│ MeterViewModel             │
│ public MeterViewModel(     │
│   IMeterService service,   │◄─── Injected
│   ILogger logger)          │
│ {                          │
│   _service = service;      │
│ }                          │
└────────────────────────────┘

Service Factory:
┌────────────────────────────┐
│ MeterServiceFactory        │
│ public static IMeterService│
│   CreateMeterService()     │
│ {                          │
│   return new              │
│     MeterService(         │
│       new DLMSConnection()│
│     );                    │
│ }                          │
└────────────────────────────┘
```

---

## State Management: UserContext

```
┌─────────────────────────────────────┐
│  App.UserContext (Static)           │
│  ┌─────────────────────────────────┐│
│  │ public static class UserContext ││
│  │ {                               ││
│  │   public static int KOP         ││  Operator ID (1-999)
│  │   public static string USN      ││  Username
│  │   public static int IDN         ││  Organization ID
│  │   public static UserToken Token ││  Session Token
│  │   public static List<Permission>││  Permissions
│  │     Permissions { get; }        ││
│  │                                 ││
│  │   public static void            ││
│  │     SetUserInfo(               ││
│  │       UserAccount user,        ││
│  │       AZI organization)        ││
│  │   {                             ││
│  │     KOP = user.KOP;             ││
│  │     USN = user.USN;             ││
│  │     IDN = organization.IDN;     ││
│  │     Permissions = user          ││
│  │       .GetPermissions(IDN);     ││
│  │   }                             ││
│  │ }                               ││
│  └─────────────────────────────────┘│
└─────────────────────────────────────┘

Accessible from anywhere:
┌─────────────────────────────────────┐
│ Other ViewModels                    │
│ Services                            │
│ Views (via binding)                 │
│ Business Logic                      │
│                                     │
│ string userName =                   │
│   App.UserContext.USN;  // "john"   │
│                                     │
│ bool canDelete =                    │
│   App.UserContext.Permissions      │
│   .Contains(Permission.DeleteUser); │
└─────────────────────────────────────┘
```

---

## Event Flow & Messaging

```
Event Published:
┌──────────────────┐
│ Some Service     │
│ Publishes Event: │
│                  │
│ DeviceConnected  │
│  (deviceId=1)    │
└────────┬─────────┘
         │ Message Bus
         ▼ Broadcasts to all subscribers
┌──────────────────────────────────────┐
│ All Subscribers                      │
│                                      │
│ [MediatorMessageSink]                │
│ public void OnDeviceConnected(       │
│   DeviceConnectedMessage msg)        │
│ {                                    │
│   // Update UI or state              │
│   RefreshDeviceList();               │
│ }                                    │
└──────────────────────────────────────┘
```

This enables loose coupling between components:
- Service doesn't know who's listening
- Listeners don't know who published
- Multiple listeners can respond to same event
- Easy to add/remove listeners without changing code
