using Assets.Core;
using Assets.Service;
using Contract;
using ResponseCode;
using System.Collections.Generic;

namespace Assets.Utility
{
    public static class UILocalizationTable
    {
        #region Attributes
        private static Dictionary<string, Dictionary<string, string>> table = new()
        {
            #region Response Code
            #region API
            {
                APICode.ClaimReaderCode.ClaimMissingUserId, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "User session is invalid. Please log in again." },
                    { Constraint.VIETNAMESE_LOCALE, "Phiên làm việc không hợp lệ. Vui lòng đăng nhập lại." }
                }
            },
            #endregion

            #region Application            
            {
                ApplicationCode.WorldContextCode.RoomLoaded, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Room data loaded successfully." },
                    { Constraint.VIETNAMESE_LOCALE, "Tải dữ liệu phòng thành công." }
                }
            },
            {
                ApplicationCode.WorldContextCode.UnloadTargetMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Failed to unload room: Target instance is missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Không thể giải phóng phòng: Không tìm thấy thực thể đích." }
                }
            },
            {
                ApplicationCode.WorldContextCode.RoomUnloading, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "The requested room is currently unloading." },
                    { Constraint.VIETNAMESE_LOCALE, "Phòng đang trong quá trình giải phóng." }
                }
            },
            {
                ApplicationCode.WorldContextCode.EntityRoomChanged, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Entity position synchronized across room boundary." },
                    { Constraint.VIETNAMESE_LOCALE, "Vị trí thực thể đã được đồng bộ xuyên ranh giới phòng." }
                }
            },

            {
                ApplicationCode.ConnectionHandlerCode.UnloadSessionPlayerInstanceNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Failed to clear session: Active player instance not found." },
                    { Constraint.VIETNAMESE_LOCALE, "Không thể xóa phiên: Không tìm thấy thực thể người chơi active." }
                }
            },
            {
                ApplicationCode.ConnectionHandlerCode.UnloadSessionTransformMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Session disconnect tracking failed: Transform component is missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi theo dấu ngắt kết nối: Thiếu thành phần Transform." }
                }
            },
            {
                ApplicationCode.ConnectionHandlerCode.LoadSessionUnauthorizedPlayer, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Session connection rejected: Authorization is invalid." },
                    { Constraint.VIETNAMESE_LOCALE, "Từ chối kết nối phiên: Xác thực không hợp lệ." }
                }
            },

            {
                ApplicationCode.DesignHandlerCode.MandatorySchemaElementsMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Upload rejected: Blueprint configuration is missing required mandatory elements." },
                    { Constraint.VIETNAMESE_LOCALE, "Từ chối tải lên: Cấu hình bản thiết kế thiếu các thành phần bắt buộc." }
                }
            },
            {
                ApplicationCode.DesignHandlerCode.ComponentSignatureMappingFailed, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Structural validation failed: Component signature mismatch." },
                    { Constraint.VIETNAMESE_LOCALE, "Xác thực cấu trúc thất bại: Chữ ký thành phần không khớp." }
                }
            },
            {
                ApplicationCode.DesignHandlerCode.ComponentDTOMappingFailed, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Data compilation failed: Component DTO conversion error." },
                    { Constraint.VIETNAMESE_LOCALE, "Biên dịch dữ liệu thất bại: Lỗi chuyển đổi DTO thành phần." }
                }
            },
            {
                ApplicationCode.DesignHandlerCode.ComponentSignatureNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Required component layout signature is missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Thiếu chữ ký bố cục thành phần bắt buộc." }
                }
            },
            {
                ApplicationCode.DesignHandlerCode.EntityDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Specified entity template configuration could not be found." },
                    { Constraint.VIETNAMESE_LOCALE, "Không tìm thấy cấu hình mẫu thực thể được chỉ định." }
                }
            },
            {
                ApplicationCode.DesignHandlerCode.RoomFilePayloadEmpty, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "The uploaded room definition file is completely empty." },
                    { Constraint.VIETNAMESE_LOCALE, "Tệp định nghĩa phòng được tải lên hoàn toàn trống." }
                }
            },
            {
                ApplicationCode.DesignHandlerCode.RoomFileInvalidJson, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Failed to read file: Invalid JSON format detected." },
                    { Constraint.VIETNAMESE_LOCALE, "Đọc tệp thất bại: Phát hiện định dạng JSON không hợp lệ." }
                }
            },
            {
                ApplicationCode.DesignHandlerCode.RoomFileSchemaParseFailed, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Room data validation failed: Structural schema mismatch." },
                    { Constraint.VIETNAMESE_LOCALE, "Xác thực dữ liệu phòng thất bại: Sơ đồ cấu trúc không khớp." }
                }
            },

            {
                ApplicationCode.GameHandlerCode.MoveSessionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Movement synchronizer rejected: Active session not found." },
                    { Constraint.VIETNAMESE_LOCALE, "Bộ đồng bộ di chuyển bị từ chối: Không tìm thấy phiên hoạt động." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.MovePlayerInstanceNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Failed to process movement: Controlled avatar instance is missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xử lý di chuyển thất bại: Thiếu thực thể nhân vật điều khiển." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.MoveTransformMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Movement processing failed: Root transform is unassigned." },
                    { Constraint.VIETNAMESE_LOCALE, "Xử lý di chuyển thất bại: Chưa gán thành phần transform gốc." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.UseItemSessionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Cannot use item: Active network session not found." },
                    { Constraint.VIETNAMESE_LOCALE, "Không thể sử dụng vật phẩm: Không tìm thấy phiên mạng hoạt động." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.UseItemPlayerInstanceNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Action failed: Player inventory controller is missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Hành động thất bại: Thiếu bộ điều khiển kho đồ người chơi." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.UseItemActionComponentMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Item usage failed: Required interaction component is missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Sử dụng vật phẩm thất bại: Thiếu thành phần tương tác bắt buộc." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.UpdateAppearanceSessionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Cosmetic update rejected: Session expired." },
                    { Constraint.VIETNAMESE_LOCALE, "Từ chối cập nhật ngoại trang: Phiên làm việc hết hạn." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.UpdateAppearancePlayerInstanceNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Appearance synchronization failed: Target avatar is missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Đồng bộ ngoại trang thất bại: Thiếu thực thể nhân vật đích." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.UpdateAppearanceComponentMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Appearance processing failed: Sprite modifier component layout missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xử lý ngoại trang thất bại: Thiếu thành phần chỉnh sửa sprite." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.UpdateAppearanceTransformMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Appearance update failed: Render target anchor is missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Cập nhật ngoại trang thất bại: Thiếu điểm neo hiển thị đích." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.EnterHubInvalidHubRoom, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Connection failed: Selected spatial instance ID is not a registered hub configuration." },
                    { Constraint.VIETNAMESE_LOCALE, "Kết nối thất bại: ID không nằm trong cấu hình vùng sảnh chung." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.EnterHubSessionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Hub migration failed: User session context missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Chuyển vùng sảnh thất bại: Thiếu ngữ cảnh phiên người dùng." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.EnterHubPlayerInstanceNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Hub transfer error: Target simulation unit is missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi chuyển vùng sảnh: Thiếu thực thể mô phỏng đích." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.BackHomeSessionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Recall action aborted: Network session state is disconnected." },
                    { Constraint.VIETNAMESE_LOCALE, "Hủy hành động dịch chuyển: Trạng thái phiên mạng đã ngắt kết nối." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.BackHomePlayerInstanceNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Recall failed: Root model instantiation is unassigned." },
                    { Constraint.VIETNAMESE_LOCALE, "Dịch chuyển thất bại: Thực thể mô hình gốc chưa được gán." }
                }
            },
            {
                ApplicationCode.GameHandlerCode.BackHomeOwnershipInstanceNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Recall failed: Home plot instance validation failed." },
                    { Constraint.VIETNAMESE_LOCALE, "Dịch chuyển thất bại: Xác thực thực thể khu đất nhà riêng lỗi." }
                }
            },

            {
                ApplicationCode.IdentityHandlerCode.UpdateProfileUserNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Profile modification failed: User record has been removed or modified." },
                    { Constraint.VIETNAMESE_LOCALE, "Chỉnh sửa hồ sơ thất bại: Bản ghi người dùng đã bị xóa hoặc thay đổi." }
                }
            },
            {
                ApplicationCode.IdentityHandlerCode.SteamAuthInvalidSteamTicket, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Steam platform authentication failed: Session ticket payload is invalid." },
                    { Constraint.VIETNAMESE_LOCALE, "Xác thực nền tảng Steam thất bại: Vé phiên làm việc không hợp lệ." }
                }
            },
            {
                ApplicationCode.IdentityHandlerCode.SteamAuthValidationFailed, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Steam handshake rejected by platform coordination server." },
                    { Constraint.VIETNAMESE_LOCALE, "Bắt tay Steam bị từ chối bởi máy chủ điều phối nền tảng." }
                }
            },
            {
                ApplicationCode.IdentityHandlerCode.RegisterEmailRequired, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Registration failed: An email address must be provided." },
                    { Constraint.VIETNAMESE_LOCALE, "Đăng ký thất bại: Bắt buộc phải cung cấp địa chỉ email." }
                }
            },
            {
                ApplicationCode.IdentityHandlerCode.RegisterEmailAlreadyExists, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Account creation rejected: This email address is already registered." },
                    { Constraint.VIETNAMESE_LOCALE, "Từ chối tạo tài khoản: Địa chỉ email này đã được đăng ký." }
                }
            },
            {
                ApplicationCode.IdentityHandlerCode.RefreshTokenUserNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Token renewal sequence rejected: Account security identifier match failed." },
                    { Constraint.VIETNAMESE_LOCALE, "Từ chối gia hạn mã thông báo: Trùng khớp định danh bảo mật tài khoản lỗi." }
                }
            },
            {
                ApplicationCode.IdentityHandlerCode.LoginEmailRequired, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Authentication error: Email text parameter cannot be empty." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi xác thực: Tham số văn bản email không được để trống." }
                }
            },
            {
                ApplicationCode.IdentityHandlerCode.LoginPasswordRequired, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Authentication error: Password text parameter cannot be empty." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi xác thực: Tham số văn bản mật khẩu không được để trống." }
                }
            },
            {
                ApplicationCode.IdentityHandlerCode.LoginInvalidCredentials, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Access denied: Incorrect email address or account security credentials." },
                    { Constraint.VIETNAMESE_LOCALE, "Từ chối truy cập: Sai địa chỉ email hoặc thông tin bảo mật tài khoản." }
                }
            },

            {
                ApplicationCode.InventoryServiceCode.RemoveTargetInventoryMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Item destruction failed: Extraction container instance is missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xóa vật phẩm thất bại: Thiếu thực thể thùng chứa trích xuất." }
                }
            },
            {
                ApplicationCode.InventoryServiceCode.CanAddTargetInventoryMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Capacity evaluation sequence aborted: Target layout unassigned." },
                    { Constraint.VIETNAMESE_LOCALE, "Hủy chuỗi đánh giá dung lượng: Bố cục đích chưa được gán." }
                }
            },
            {
                ApplicationCode.InventoryServiceCode.CanAddInventoryDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Capacity evaluation failed: Target container schema missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Đánh giá dung lượng thất bại: Thiếu sơ đồ thùng chứa đích." }
                }
            },
            {
                ApplicationCode.InventoryServiceCode.CanAddItemDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Capacity evaluation failed: Evaluated item structure key missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Đánh giá dung lượng thất bại: Thiếu khóa cấu trúc vật phẩm được đánh giá." }
                }
            },

            {
                ApplicationCode.RoomSpatialFactoryCode.RehydrateDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Spatial rehydration failed: Structural definition layout missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Tái cấu trúc không gian thất bại: Thiếu bố cục định nghĩa cấu trúc." }
                }
            },
            {
                ApplicationCode.RoomSpatialFactoryCode.RehydrateRoomWithoutCells, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Spatial rehydration aborted: Room metadata contains zero spatial grid nodes." },
                    { Constraint.VIETNAMESE_LOCALE, "Hủy tái cấu trúc không gian: Dữ liệu phòng chứa không nút lưới không gian." }
                }
            },
            {
                ApplicationCode.RoomSpatialFactoryCode.CreateDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Spatial allocation failed: Blueprint definition index key missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Cấp phát không gian thất bại: Thiếu khóa chỉ mục định nghĩa bản thiết kế." }
                }
            },
            {
                ApplicationCode.RoomSpatialFactoryCode.CreateRoomWithoutCells, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Spatial instantiation failed: Grid coordinate matrices missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Khởi tạo không gian thất bại: Thiếu ma trận tọa độ lưới." }
                }
            },

            {
                ApplicationCode.SnapshotComponentFactoryCode.SnapshotTypeNotSupported, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "State serialization failed: Provided snapshot type signature is unmapped." },
                    { Constraint.VIETNAMESE_LOCALE, "Tuần tự hóa trạng thái lỗi: Chữ ký loại ảnh chụp trạng thái chưa được ánh xạ." }
                }
            },
            {
                ApplicationCode.SnapshotComponentFactoryCode.AIDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Failed to compile snapshot: Behavior tree structural parameters missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Biên dịch ảnh chụp trạng thái lỗi: Thiếu tham số cấu trúc cây hành vi." }
                }
            },
            {
                ApplicationCode.SnapshotComponentFactoryCode.CollisionDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Failed to compile snapshot: Boundary collider layout metrics missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Biên dịch ảnh chụp trạng thái lỗi: Thiếu số đo bố cục va chạm ranh giới." }
                }
            },
            {
                ApplicationCode.SnapshotComponentFactoryCode.ProjectileDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Failed to compile snapshot: Kinematic ballistic coefficient data missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Biên dịch ảnh chụp trạng thái lỗi: Thiếu dữ liệu hệ số đạn động lực học." }
                }
            },

            {
                ApplicationCode.EntityInstanceFactoryCode.InvalidContextType, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Instance generation failed: Context container type mismatch." },
                    { Constraint.VIETNAMESE_LOCALE, "Tạo thực thể thất bại: Không khớp loại thùng chứa ngữ cảnh." }
                }
            },
            {
                ApplicationCode.EntityInstanceFactoryCode.EntityTypeNotSupported, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Factory compilation error: Entity structure class mapping not supported." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi biên dịch nhà máy: Ánh xạ lớp cấu trúc thực thể không được hỗ trợ." }
                }
            },
            {
                ApplicationCode.EntityInstanceFactoryCode.EntityDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Simulation unit construction failed: Archetype blueprint metadata missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xây dựng đơn vị mô phỏng thất bại: Thiếu dữ liệu bản thiết kế nguyên mẫu." }
                }
            },
            {
                ApplicationCode.EntityInstanceFactoryCode.LifetimeDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Simulation unit construction failed: Active decay timeline parameters missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xây dựng đơn vị mô phỏng thất bại: Thiếu tham số dòng thời gian phân rã." }
                }
            },
            {
                ApplicationCode.EntityInstanceFactoryCode.ProjectileDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Simulation unit construction failed: Physics vector configuration missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xây dựng đơn vị mô phỏng thất bại: Thiếu cấu hình vectơ vật lý." }
                }
            },
            {
                ApplicationCode.EntityInstanceFactoryCode.TriggeredEffectDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Simulation unit construction failed: Status effect payload lookup missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xây dựng đơn vị mô phỏng thất bại: Thiếu tra cứu dữ liệu hiệu ứng trạng thái." }
                }
            },
            {
                ApplicationCode.EntityInstanceFactoryCode.CharacteristicDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Simulation unit construction failed: Core stat attribution schema missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xây dựng đơn vị mô phỏng thất bại: Thiếu sơ đồ thuộc tính chỉ số cốt lõi." }
                }
            },
            {
                ApplicationCode.EntityInstanceFactoryCode.InventoryDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Simulation unit construction failed: Internal storage structural key missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xây dựng đơn vị mô phỏng thất bại: Thiếu khóa cấu trúc lưu trữ nội bộ." }
                }
            },
            {
                ApplicationCode.EntityInstanceFactoryCode.AppearanceDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Simulation unit construction failed: Material sprite map missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xây dựng đơn vị mô phỏng thất bại: Thiếu bản đồ sprite chất liệu." }
                }
            },
            {
                ApplicationCode.EntityInstanceFactoryCode.AIDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Simulation unit construction failed: Runtime AI brain file missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xây dựng đơn vị mô phỏng thất bại: Thiếu tệp não bộ AI runtime." }
                }
            },
            {
                ApplicationCode.EntityInstanceFactoryCode.CollisionDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Simulation unit construction failed: Physics bounding mesh metrics missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xây dựng đơn vị mô phỏng thất bại: Thiếu số đo lưới giới hạn vật lý." }
                }
            },

            {
                ApplicationCode.EntitySpawnServiceCode.ActivateTransformMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Activation sequence failed: Scene position transform reference missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Chuỗi kích hoạt thất bại: Thiếu tham chiếu transform vị trí cảnh." }
                }
            },
            {
                ApplicationCode.EntitySpawnServiceCode.TransitionTransformMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Cross-room transition sequence failed: Target transform unassigned." },
                    { Constraint.VIETNAMESE_LOCALE, "Chuỗi chuyển tiếp xuyên phòng thất bại: Chưa gán transform đích." }
                }
            },
            {
                ApplicationCode.EntitySpawnServiceCode.SpawnEntityCreationFailed, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Allocation error: Spatial runner could not create entity memory footprint." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi cấp phát: Trình chạy không gian không thể tạo vùng nhớ thực thể." }
                }
            },

            {
                ApplicationCode.InitializationServiceCode.RoomDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Room generation sequence failed: Static blueprint template data key missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Chuỗi tạo phòng thất bại: Thiếu khóa dữ liệu mẫu bản thiết kế tĩnh." }
                }
            },
            {
                ApplicationCode.InitializationServiceCode.NoSpawnCellFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Room instantiation error: Valid grid coordinate for entity landing zone missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi khởi tạo phòng: Thiếu tọa độ lưới hợp lệ cho vùng đáp thực thể." }
                }
            },

            {
                ApplicationCode.PartyServiceCode.RunAlreadyRegistered, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Party creation failed: Matchmaking track record already initialized." },
                    { Constraint.VIETNAMESE_LOCALE, "Tạo tổ đội thất bại: Bản ghi theo vết ghép trận đã được khởi tạo." }
                }
            },
            {
                ApplicationCode.PartyServiceCode.PlayerAlreadyInRun, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Operation rejected: A player in your party is already locked in an active simulation session." },
                    { Constraint.VIETNAMESE_LOCALE, "Hành động bị từ chối: Một người chơi trong đội hiện đang kẹt trong một phiên mô phỏng khác." }
                }
            },

            {
                ApplicationCode.RoomMigrationServiceCode.TransformMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Migration failed: Origin coordinate system transform reference missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Chuyển vùng thất bại: Thiếu tham chiếu transform hệ tọa độ nguồn." }
                }
            },
            {
                ApplicationCode.RoomMigrationServiceCode.RoomDefinitionNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Migration failed: Destination room schema index key missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Chuyển vùng thất bại: Thiếu khóa chỉ mục sơ đồ phòng đích." }
                }
            },
            {
                ApplicationCode.RoomMigrationServiceCode.PlayerSpawnRuleMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Migration validation failed: Destination entry node validation rule missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Xác thực chuyển vùng thất bại: Thiếu quy tắc xác thực nút nhập cảnh đích." }
                }
            },
            {
                ApplicationCode.RoomMigrationServiceCode.SpawnCellNotFound, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Migration sequence aborted: Gate link landing coordinate grid unmapped." },
                    { Constraint.VIETNAMESE_LOCALE, "Hủy chuỗi chuyển vùng: Lưới tọa độ đáp của liên kết cổng chưa được ánh xạ." }
                }
            },

            {
                ApplicationCode.ResidencyServiceCode.RoomSnapshotPersistenceFailed, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Background persistence sequence failed: Snapshot stream write error." },
                    { Constraint.VIETNAMESE_LOCALE, "Chuỗi lưu trữ nền thất bại: Lỗi ghi luồng ảnh chụp trạng thái." }
                }
            },
            {
                ApplicationCode.ResidencyServiceCode.RoomSpatialNotFoundInRuntime, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "System orchestration layer failure: Active room instance tracker lost from RAM." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi tầng điều phối hệ thống: Mất dấu vết thực thể phòng hoạt động khỏi RAM." }
                }
            },
            {
                ApplicationCode.ResidencyServiceCode.StateHeartbeatReport, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Telemetry synchronized successfully: Node heartbeat recorded." },
                    { Constraint.VIETNAMESE_LOCALE, "Đồng bộ đo lường thành công: Đã ghi nhận nhịp tim của nút mạng." }
                }
            },
            #endregion

            #region Domain
            {
                DomainCode.UserCode.InvalidId, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Invalid user ID configuration." },
                    { Constraint.VIETNAMESE_LOCALE, "ID người dùng không hợp lệ." }
                }
            },
            {
                DomainCode.UserCode.InvalidName, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "The provided username is invalid." },
                    { Constraint.VIETNAMESE_LOCALE, "Tên người dùng không hợp lệ." }
                }
            },
            {
                DomainCode.UserCode.MissingAuth, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Authentication credentials are missing." },
                    { Constraint.VIETNAMESE_LOCALE, "Thiếu thông tin xác thực." }
                }
            },
            {
                DomainCode.UserCode.PasswordNotSet, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Account password has not been set." },
                    { Constraint.VIETNAMESE_LOCALE, "Mật khẩu tài khoản chưa được thiết lập." }
                }
            },
            {
                DomainCode.UserCode.InvalidCredentials, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Incorrect username or password." },
                    { Constraint.VIETNAMESE_LOCALE, "Tên đăng nhập hoặc mật khẩu không chính xác." }
                }
            },
            {
                DomainCode.UserCode.InvalidRefreshToken, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "The session refresh token is invalid." },
                    { Constraint.VIETNAMESE_LOCALE, "Token làm mới phiên không hợp lệ." }
                }
            },
            {
                DomainCode.UserCode.ExpiredRefreshToken, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Your session has expired. Please log in again." },
                    { Constraint.VIETNAMESE_LOCALE, "Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại." }
                }
            },
            {
                DomainCode.UserCode.InvalidDob, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Invalid date of birth format or value." },
                    { Constraint.VIETNAMESE_LOCALE, "Ngày sinh không hợp lệ." }
                }
            },
            {
                DomainCode.UserCode.InvalidGender, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Selected gender is invalid." },
                    { Constraint.VIETNAMESE_LOCALE, "Giới tính không hợp lệ." }
                }
            },

            {
                DomainCode.PasswordCode.PasswordRequired, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Password cannot be left blank." },
                    { Constraint.VIETNAMESE_LOCALE, "Mật khẩu không được để trống." }
                }
            },

            {
                DomainCode.CollisionDefinitionCode.WidthNegative, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Collision box width cannot be negative." },
                    { Constraint.VIETNAMESE_LOCALE, "Chiều rộng hộp va chạm không thể âm." }
                }
            },
            {
                DomainCode.CollisionDefinitionCode.HeightNegative, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Collision box height cannot be negative." },
                    { Constraint.VIETNAMESE_LOCALE, "Chiều cao hộp va chạm không thể âm." }
                }
            },
            {
                DomainCode.CollisionDefinitionCode.RadiusNegative, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Collision circle radius cannot be negative." },
                    { Constraint.VIETNAMESE_LOCALE, "Bán kính vòng tròn va chạm không thể âm." }
                }
            },
            {
                DomainCode.CollisionDefinitionCode.BoxWidthMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Box dimension missing: Width is required." },
                    { Constraint.VIETNAMESE_LOCALE, "Thiếu kích thước hình hộp: Yêu cầu chiều rộng." }
                }
            },
            {
                DomainCode.CollisionDefinitionCode.BoxHeightMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Box dimension missing: Height is required." },
                    { Constraint.VIETNAMESE_LOCALE, "Thiếu kích thước hình hộp: Yêu cầu chiều cao." }
                }
            },
            {
                DomainCode.CollisionDefinitionCode.CircleRadiusMissing, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Circle dimension missing: Radius is required." },
                    { Constraint.VIETNAMESE_LOCALE, "Thiếu kích thước hình tròn: Yêu cầu bán kính." }
                }
            },
            {
                DomainCode.CollisionDefinitionCode.UnsupportedShapeType, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "The specified collision shape type is not supported." },
                    { Constraint.VIETNAMESE_LOCALE, "Loại hình dạng va chạm không được hỗ trợ." }
                }
            },

            {
                DomainCode.LocaleCode.CanNotDisableDefault, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "The default system language cannot be disabled." },
                    { Constraint.VIETNAMESE_LOCALE, "Không thể tắt ngôn ngữ mặc định của hệ thống." }
                }
            },

            {
                DomainCode.CharacteristicInstanceCode.NotAVitalAttribute, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "The targeted attribute is not designated as a vital attribute." },
                    { Constraint.VIETNAMESE_LOCALE, "Thuộc tính được chọn không phải là thuộc tính sinh tồn (vital)." }
                }
            },
            {
                DomainCode.CharacteristicInstanceCode.NotACoreAttribute, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "The targeted attribute is not designated as a core attribute." },
                    { Constraint.VIETNAMESE_LOCALE, "Thuộc tính được chọn không phải là thuộc tính cốt lõi (core)." }
                }
            },

            {
                DomainCode.SpatialIndexCode.RoomSpatialNotFoundOnEntityAdded, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Spatial system error: Room space not found when adding entity." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi hệ thống không gian: Không tìm thấy không gian phòng khi thêm thực thể." }
                }
            },
            {
                DomainCode.SpatialIndexCode.RoomSpatialNotFoundOnEntityMoved, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Spatial system error: Room space not found when moving entity." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi hệ thống không gian: Không tìm thấy không gian phòng khi di chuyển thực thể." }
                }
            },

            {
                DomainCode.WorldCode.EntityInstanceNotFoundOnMoved, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "World synchronization error: Entity instance not found during movement." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi đồng bộ thế giới: Không tìm thấy thực thể khi tiến hành di chuyển." }
                }
            },
            {
                DomainCode.WorldCode.EntityInstanceNotFoundOnRoomChanged, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "World synchronization error: Entity instance not found during room transition." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi đồng bộ thế giới: Không tìm thấy thực thể khi chuyển phòng." }
                }
            },

            {
                DomainCode.CollisionShapeMapperCode.InvalidShapeType, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Mapping failed: Provided configuration contains an invalid shape type." },
                    { Constraint.VIETNAMESE_LOCALE, "Ánh xạ thất bại: Cấu hình chứa loại hình dạng va chạm không hợp lệ." }
                }
            },

            {
                DomainCode.EntityDefinitionSchemaCode.EntityTypeNotConfigured, new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Schema evaluation failed: Entity type has no valid configuration definition." },
                    { Constraint.VIETNAMESE_LOCALE, "Lỗi sơ đồ cấu trúc: Loại thực thể chưa được thiết lập cấu hình định nghĩa." }
                }
            },
            #endregion
            #endregion

            #region UI
            {
                "toast.btn-ok", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "OK" },
                    { Constraint.VIETNAMESE_LOCALE, "Đồng ý" }
                }
            },

            {
                "sign-up.btn-signup", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign Up" },
                    { Constraint.VIETNAMESE_LOCALE, "Đăng ký" }
                }
            },
            {
                "sign-up.placeholder-email", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Email" },
                    { Constraint.VIETNAMESE_LOCALE, "Email" }
                }
            },
            {
                "sign-up.placeholder-password", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Password" },
                    { Constraint.VIETNAMESE_LOCALE, "Mật khẩu" }
                }
            },
            {
                "sign-up.placeholder-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Name" },
                    { Constraint.VIETNAMESE_LOCALE, "Tên" }
                }
            },
            {
                "sign-up.label-view", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign Up" },
                    { Constraint.VIETNAMESE_LOCALE, "Đăng ký" }
                }
            },
            {
                "sign-up.label-email", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Email Address" },
                    { Constraint.VIETNAMESE_LOCALE, "Địa chỉ Email" }
                }
            },
            {
                "sign-up.label-password", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Password" },
                    { Constraint.VIETNAMESE_LOCALE, "Mật khẩu" }
                }
            },
            {
                "sign-up.label-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Display Name" },
                    { Constraint.VIETNAMESE_LOCALE, "Tên hiển thị" }
                }
            },

            {
                "sign-in.btn-signin", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign In" },
                    { Constraint.VIETNAMESE_LOCALE, "Đăng nhập" }
                }
            },
            {
                "sign-in.placeholder-email", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Email" },
                    { Constraint.VIETNAMESE_LOCALE, "Email" }
                }
            },
            {
                "sign-in.placeholder-password", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Password" },
                    { Constraint.VIETNAMESE_LOCALE, "Mật khẩu" }
                }
            },
            {
                "sign-in.label-view", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign In" },
                    { Constraint.VIETNAMESE_LOCALE, "Đăng nhập" }
                }
            },
            {
                "sign-in.label-email", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Email Address" },
                    { Constraint.VIETNAMESE_LOCALE, "Địa chỉ Email" }
                }
            },
            {
                "sign-in.label-password", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Password" },
                    { Constraint.VIETNAMESE_LOCALE, "Mật khẩu" }
                }
            },

            {
                "setting-menu.label-screen-size", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Screen Size" },
                    { Constraint.VIETNAMESE_LOCALE, "Kích thước màn hình" }
                }
            },
            {
                "setting-menu.label-locale", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Languages" },
                    { Constraint.VIETNAMESE_LOCALE, "Ngôn ngữ" }
                }
            },

            {
                "session-registry.label-view", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Session Registry" },
                    { Constraint.VIETNAMESE_LOCALE, "Danh sách phiên chơi" }
                }
            },
            {
                "session-registry.btn-list", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sessions" },
                    { Constraint.VIETNAMESE_LOCALE, "Phiên chơi" }
                }
            },
            {
                "session-registry.btn-create", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Create" },
                    { Constraint.VIETNAMESE_LOCALE, "Tạo mới" }
                }
            },
            {
                "session-entry.btn-load", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Load" },
                    { Constraint.VIETNAMESE_LOCALE, "Tải" }
                }
            },

            {
                "session-create.btn-create", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Create Session" },
                    { Constraint.VIETNAMESE_LOCALE, "Tạo phiên chơi" }
                }
            },

            {
                "main-menu.btn-steamauth", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Steam Authenticate" },
                    { Constraint.VIETNAMESE_LOCALE, "Đăng nhập bằng Steam" }
                }
            },
            {
                "main-menu.btn-signin", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign In" },
                    { Constraint.VIETNAMESE_LOCALE, "Đăng nhập" }
                }
            },
            {
                "main-menu.btn-signup", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign Up" },
                    { Constraint.VIETNAMESE_LOCALE, "Đăng ký" }
                }
            },
            {
                "main-menu.btn-setting", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Settings" },
                    { Constraint.VIETNAMESE_LOCALE, "Cài đặt" }
                }
            },
            {
                "main-menu.btn-quit", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Quit" },
                    { Constraint.VIETNAMESE_LOCALE, "Thoát Game" }
                }
            },

            {
                "sign-up-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign Up UI" },
                    { Constraint.VIETNAMESE_LOCALE, "Giao diện Đăng ký" }
                }
            },

            {
                "sign-in-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign In UI" },
                    { Constraint.VIETNAMESE_LOCALE, "Giao diện Đăng nhập" }
                }
            },

            {
                "hud-setting-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Setting UI" },
                    { Constraint.VIETNAMESE_LOCALE, "Giao diện Cài đặt Trong Game" }
                }
            },

            {
                "toast-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Toast UI" },
                    { Constraint.VIETNAMESE_LOCALE, "Giao diện Thông báo" }
                }
            },

            {
                "loading-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Loading UI" },
                    { Constraint.VIETNAMESE_LOCALE, "Giao diện Tải" }
                }
            },

            {
                "inventory-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "HUD: Inventory UI" },
                    { Constraint.VIETNAMESE_LOCALE, "HUD: Giao diện Túi đồ" }
                }
            },

            {
                "hud-utils-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "HUD: Utils UI" },
                    { Constraint.VIETNAMESE_LOCALE, "HUD: Giao diện Tiện ích" }
                }
            },

            {
                "customize-character-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Customize Character UI" },
                    { Constraint.VIETNAMESE_LOCALE, "Giao diện Tùy chỉnh Nhân vật" }
                }
            },

            {
                "cursor-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Cursor and Cursor Targets" },
                    { Constraint.VIETNAMESE_LOCALE, "Con trỏ và Mục tiêu Con trỏ" }
                }
            },

            {
                "console-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "HUD: Console" },
                    { Constraint.VIETNAMESE_LOCALE, "HUD: Bảng điều khiển" }
                }
            },

            {
                "main-menu-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Main Menu UI" },
                    { Constraint.VIETNAMESE_LOCALE, "Giao diện Menu Chính" }
                }
            },

            {
                "setting-menu-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Setting Menu UI" },
                    { Constraint.VIETNAMESE_LOCALE, "Giao diện Menu Cài đặt" }
                }
            },

            {
                "session-registry-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Session Registry UI" },
                    { Constraint.VIETNAMESE_LOCALE, "Giao diện Danh sách Phiên chơi" }
                }
            }
            #endregion
        };
        #endregion

        #region Properties
        #endregion

        #region Methods
        public static string Get(
            string key)
        {
            if (table.TryGetValue(key, out var localized))
            {
                var settingService = ServiceLocator.Get<SettingService>();

                if (localized.TryGetValue(settingService.GetCurrentLocale(), out var value))
                    return value;

                if (localized.TryGetValue(Constraint.DEFAULT_LOCALE, out var fallback))
                    return fallback;
            }

            return key;
        }
        #endregion
    }
}