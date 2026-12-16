'**************************************************
'Copyright	    : BD_PROLEAD, MCC, KOLKATA
'Source	        : App_Code/Constant.vb
'Created Date	: 16-August-2007
'Created By	    : Saravanan
'Version	    : R01.00.00
'Description	: Code behind file for Project Constant Class

'Modified By       Modified On       Version         Reason

'*************************************************************


Imports Microsoft.VisualBasic

Public Class Constant

    Public Class Common
        Public Const PREVIEW_CATG As String = "PREVIEW_CATG"
        Public Const BDSitePassKey As String = "mccisnowkwc"

        Public Const Company As String = "Berger"
        Public Const ChangePwd As String = "9999"
        Public Const LovCode_City As String = "CITY"
        Public Const LovCode_AREA As String = "AREA"
        Public Const LovCode_STATE As String = "STATE"
        Public Const LovCode_Country As String = "COUNTRY"
        Public Const Project_Type As String = "MKT_TYPE"
        Public Const Land_Category As String = "LAND_CATG"

        Public Const ActiveStatus As String = "Y"
        Public Const REGION As String = "REGION"
        Public Const InActiveStatus As String = "N"
        Public Const Active As String = "Active"
        Public Const InActive As String = "InActive"

        Public Const All As String = "All"
        Public Const Selec As String = "Select"
        Public Const Doc_Type As String = "DOC_TYPE"
        Public Const Yes As String = "Yes"
        Public Const No As String = "No"

        Public Const Null As String = "Null"
        Public Const UserGroupMarketing As String = "MARKETING"
        Public Const UserGroupMarketingManager As String = "MKT_MANAGER"

        Public Const Lov_Vend_Branch As String = "Branch"
        Public Const Lov_Department As String = "Dept"
        Public Const Lov_Employee_Type As String = "Emp_Type"
        Public Const Lov_Designation As String = "Emp_Desig"
        Public Const Lov_Team As String = "Team"
        Public Const Lov_Sep_Reason As String = "Sep_Reason"

        Public Const Lov_Prod_Group As String = "PRD_GROUP"
        Public Const Lov_gift_Group As String = "GIFT_GROUP"
        Public Const Lov_Prod_Classification As String = "PRD_CLASSF"
        Public Const Lov_Prod_From As String = "PRD_FROM"
        Public Const Lov_UOM As String = "UOM"

        Public Const LEAD_TYPE_ND = "ND"
        Public Const LEAD_TYPE_XP = "XP"
        Public Const LEAD_TYPE_MR = "MR"

        Public Const CUSTOMER_DEALERSHIP_TYPE As String = "CUSTOMER_DEALERSHIP_TYPE"
        Public Const LEAD_STATUS As String = "LEAD_STATUS"
        Public Const DM_UPDATE_LEAD_STATUS As String = "DM_UPDATE_LEAD_STATUS"
        Public Const TSI_UPDATE_LEAD_STATUS = "TSI_UPDATE_LEAD_STATUS"
        Public Const ND_CANCEL_REMARKS = "ND_CANCEL_REMARKS"
        Public Const DEALER_SUBDEALER = "DEALER_SUBDEALER"


        Public Const Lov_Title As String = "Lov_Title"

        Public Const ApproveStatus As String = "APPROVED"

        Public Const PdfFormat As String = "PdfFormat"
        Public Const ExcelFormat As String = "ExcelFormat"
        Public Const WordFormat As String = "WordFormat"

        Public Const FromDate As String = "01/01/2000"
        Public Const Todate As String = "31/12/2020"

        Public Const SubmitSuccess As String = "SubmitSuccess"
        Public Const SubmitFail As String = "SubmitFail"
        Public Const UploadSuccess As String = "UploadSuccess"
        Public Const UploadFail As String = "UploadFail"
        Public Const DeleteSuccess As String = "DeleteSuccess"
        Public Const DeleteFail As String = "DeleteFail"

        Public Const Lov_DOC_EXT As String = "DOCUMENT_EXTENSION"

        Public Const SMTP_HOST As String = "216.12.200.133"
        Public Const SMTP_PORT As Integer = 25

        Public Const MAIL_NETWORK_CREDENTIAL_USERNAME As String = "mailservice@bergerapps.in"
        Public Const MAIL_NETWORK_CREDENTIAL_PASSWORD As String = "ram1653$"

        Public Const RegistrationStatus_Pending As String = "Pending"
        Public Const RegistrationStatus_Approved As String = "Approved"
        Public Const RegistrationStatus_Rejected As String = "Rejected"

        'Public Const CrmBridgeUrl As String = "http://103.227.62.161/CRMBRIDGE/WebServiceBridge.asmx/GetResponseFromCrm"
        Public Const CrmBridgeParam_Url As String = "url"
        Public Const CrmBridgeParam_Pwd As String = "pwd"
        Public Const CrmBridgePassword As String = "bridgecrm1653"
        'Public Const SERVICE_BASE_URL_CRM As String = "http://14.141.228.221:6545/"
        Public Const SERVICE_BASE_URL_CRM As String = "http://bpilcrm.bergerindia.com:6545/"
        Public Const SERVICE_ACCESS_CRM As String = SERVICE_BASE_URL_CRM + "AccessCRM.svc/"

        Public Const SERVICE_BASE_URL_CRM_NEW As String = "http://bpilcrm.bergerindia.com:6545/"
        Public Const SERVICE_ACCESS_CRM_NEW As String = SERVICE_BASE_URL_CRM_NEW + "WCF_BD_Apps.svc/"

        ''==========XP APP CRM SERVICE==============================================
        Public Const SERVICE_BASE_URL_CRM_BD As String = "http://bpilcrm.bergerindia.com:6555/"
        Public Const SERVICE_ACCESS_CRM_BD As String = SERVICE_BASE_URL_CRM_BD + "WCF_BD_Apps.svc/"

        Public Const XpLeadsPassKey As String = "mccisnowkwc"
        Public Const SERVICE_BASE_URL_BERGER_APPS As String = "https://bpilweb.bergerindia.com/xpleads/"
        Public Const SERVICE_ACCESS_BERGER_APPS As String = SERVICE_BASE_URL_BERGER_APPS + "WebServiceJCCDetails.asmx"

        '=======Token Redemption==============
        'Public Const SERVICE_BASE_URL_CRM_TOKEN As String = "http://14.141.228.221:6545/"
        Public Const SERVICE_BASE_URL_CRM_TOKEN As String = "http://bpilcrm.bergerindia.com:6545/"
        Public Const SERVICE_ACCESS_CRM_TOKEN As String = SERVICE_BASE_URL_CRM_TOKEN + "AccessCRM.svc/"


        Public Const SERVICE_BASE_URL_BERGER_APPS_MPKYC As String = "https://bpilweb.bergerindia.com/mpkyc/"
        Public Const SERVICE_ACCESS_BERGER_APPS_MPKYC As String = SERVICE_BASE_URL_BERGER_APPS_MPKYC + "WebServicePainter.asmx/"

        '====== CN59 Scheme Service FOR BS TRACKER =========

        Public Const BSTrackerPassKey As String = "mcckwcmobappdlrbstracker"
        Public Const SERVICE_BASE_URL_BERGER_BST_APPS As String = "http://bpilweb.bergerindia.com/bstracker/"
        Public Const SERVICE_ACCESS_BERGER_BST_APPS As String = SERVICE_BASE_URL_BERGER_BST_APPS + "WebServiceScheme.asmx/"

        ''======= GST ======================
        Public Const GSTCompany As String = "Berger"
        Public Const GSTPassKey As String = "0GB95490"

        ''======= Budget ======================
        Public Const BudgetPreYear As String = "2122"
        Public Const BudgetFinYear As String = "2223"
        Public Const BudgetFinYearView As String = "2022-2023"

        Public Const Budget2324PreYear As String = "2223"
        Public Const Budget2324FinYear As String = "2324"
        Public Const Budget2324FinYearView As String = "2023-2024"

        Public Const Portal_Name_Retail As String = "RETAIL"
        Public Const Visit_Page_HO As String = "APPROVAL-HO"
        Public Const Visit_Page_ASM As String = "APPROVAL-ASM"
        Public Const Mahabali_App_Name As String = "BPIL_APP"
        Public Const CONSUMERDB As String = "[CONSUMER_APP_DB]."
        Public Const ProductImageAbsPath As String = "images/product/"
        Public Const BD_APP_DB As String = "[BD_APP_DB].[dbo]."
        Public Const APPLICATORPRODB As String = "[APPLICARORPRODB].[dbo]."
        Public Const ShadeCardToolsAbsPath As String = "documents/shade-card-tools/"


        Public Const SmsProviderAirtel As String = "A"

        Public Const ApplicationName As String = "MOB_BPIL_TRACKING"
        Public Const AuthKeyBergerSms As String = "CHFDERTIOMNHGTAALOY"
        Public Const REASON_TYPE As String = "LOST_REASON_55"
        Public Const DEPOT_APPROVAL_LEVEL As String = "LVL1"
        Public Const RSM_APPROVAL_LEVEL As String = "LVL2"

        '===============COLOR BANK PORTAL LINK==================
        Public Const SERVICE_CBANK_PASSKEY As String = "ram1653$"

        Public Const TO_TSI As String = "to_tsi"
        Public Const TO_ASM As String = "to_asm"
        Public Const TO_CUSTOMER As String = "to_customer"
        Public Const TO_USER As String = "to_user"

        Public Const Communication_Medium_Email As String = "email"
        Public Const Communication_Medium_SMS As String = "sms"
        Public Const Communication_Medium_WP As String = "wp"

        Public Const COCO_CANCEL_REASON = "COCO_CANCEL_REASON"
        Public Const ExceptionSMSMobileNos As String = "9874373682,9903608344,7595067792"

        Public Const IN_PROGRESS As String = "IN-PROGRESS"
        Public Const BK_BOOKED As String = "BOOKED"

        Public Const RSM_APPROVE As String = "RSM-APPROVE"
        Public Const DM_APPROVE As String = "DM-APPROVE"
        Public Const HO_APPROVE As String = "HO-APPROVE"
        Public Const Received As String = "RECEIVED"
        Public Const HO_RECEIVED As String = "HO-RECEIVED"
        Public Const HO_PROCESSING As String = "HO-PROCESSING"

        Public Const REGION_TYPE As String = "REGION_TYPE"

        'MCC SALESFORCE API DETAILS

        ' Public Const SERVICE_BASE_URL_MCC_SALESFORCE As String = "https://bpilmbsfuat.bergerindia.com/salesforceapi/"
        Public Const SALESFORCE_DB As String = "[SALESFORCE_DB]."
        Public Const SERVICE_BASE_URL_MCC_SALESFORCE As String = "https://bpilmobile.bergerindia.com/SALESFORCE/"
        Public Const SERVICE_ACCESS_MCC_SALESFORCE_AUTHKEY As String = "xYC5bdEfGh6IjK1LmN4oPqRgsT7ujVwX8B"
        Public Const Budget2425PreYear As String = "2324"
        Public Const Budget2425FinYear As String = "2425"
        Public Const Budget2425FinYearView As String = "2024-2025"

        Public Const Budget2526PreYear As String = "2425"
        Public Const Budget2526FinYear As String = "2526"
        Public Const Budget2526FinYearView As String = "2025-2026"

        Public Const Budget2627PreYear As String = "2526"
        Public Const Budget2627FinYear As String = "2627"
        Public Const Budget2627FinYearView As String = "2026-2027"

        '====== RMA Notification (centralized mail trigger) ====================

        ' Event-type strings consumed by SP [rma_get_notification_data] and
        ' written to [rma_mail_log].event_type. Mirrors RMANotificationEvent
        ' (kept here too so caller pages don't need to import the entity file).
        Public Const RMA_EVT_INVOICE_RETURN_SUBMITTED As String = "RMA_INVOICE_RETURN_SUBMITTED"
        Public Const RMA_EVT_INVOICE_RETURN_APPROVED As String = "RMA_INVOICE_RETURN_APPROVED"
        Public Const RMA_EVT_INVOICE_RETURN_REJECTED As String = "RMA_INVOICE_RETURN_REJECTED"

        Public Const RMA_PLATFORM_MOBILE As String = "MOBILE"
        Public Const RMA_PLATFORM_PORTAL As String = "PORTAL"

        Public Const UrbanMeetExpenseHoApprovalSearchCriteria As String = "UrbanMeetExpenseHoApprovalSearchCriteria"

    End Class

    Public Class SessionKeys
        Public Const Sub_Scheme_ID As String = "Sub_Scheme_ID"
        Public Const PreviewID As String = "PreviewID"
        Public Const PreviewType As String = "PreviewType"
        Public Const GenId As String = "RegistrationId"
        Public Const HPPreviewID As String = "HPPreviewID"
        Public Const HPPreviewType As String = "HPPreviewType"


        Public Const PType As String = "PType"
        Public Const HPType As String = "HPType"

        'Added session to maintain the following values in session
        Public Const UserInfo As String = "UserInfo"

        Public Const User As String = "User"
        Public Const Company As String = "Company"
        Public Const UID As String = "UID"
        Public Const UFN As String = "UFN"
        Public Const ULN As String = "ULN"
        Public Const UEMAIL As String = "UEMAIL"
        Public Const DEPT As String = "DEPT"
        Public Const AjaxPrevLocation As String = "AjaxPrevLocation"
        Public Const ErrMessage As String = "Err: Contact Administrator"

        Public Const UserId As String = "UserId"



        Public Const Roles As String = "Roles"

        Public Const CurrentYear As String = "CurrentYear"

        Public Const finweekstartdate As String = "finweekstartdate"
        Public Const finweekenddate As String = "finweekenddate"
        Public Const UserIncharge As String = "UserIncharge"

        Public Const BackPageInfo As String = "BackPageInfo"

        'Lead List Constants
        Public Const PainterSchemeSearchCriteria As String = "PainterSchemeSearchCriteria"

        Public Const LovDetailsSearchInfo As String = "LovDetailsSearchInfo"
        Public Const FormMenuSearchInfo As String = "FormMenuSearchInfo"
        Public Const SerialControlSearchInfo As String = "SerialControlSearchInfo"


        Public Const UPListSearchInfo As String = "UPListSearchInfo"
        Public Const DepotName As String = "DepotName"

        'File view
        Public Const File_Type As String = "File_Type"
        Public Const orderNo As String = "orderNo"
        Public Const Code As String = "Code"
        Public Const ID As String = "ID"
        Public Const DOC As String = "DOC"

        Public Const Account_Code As String = "Account_Code"
        Public Const Site_Code As String = "Site_Code"

        Public Const SchemeCode As String = "SchemeCode"
        Public Const SubSchemeCode As String = "SubSchemeCode"
        Public Const VendorCode As String = "VendorCode"
        Public Const DepotCode As String = "DepotCode"

        Public Const SchemeID As String = "SchemeID"

        Public Const DealerCode As String = "DealerCode"
        Public Const Mode As String = "Mode"
        Public Const GiftType As String = "GiftType"
        Public Const SchemeName As String = "SchemeName"

        Public Const SchemeDetailsSearchCriteria As String = "SchemeDetailsSearchCriteria"
        Public Const UserProfileSearchCriteria As String = "UserProfileSearchCriteria"
        Public Const RetailProjectSearchCriteria As String = "RetailProjectSearchCriteria"
        Public Const DealerSearchCriteria As String = "DealerSearchCriteria"
        Public Const PersonDetails As String = "PersonDetails"
        Public Const PainterSearchCriteria As String = "PainterSearchCriteria"
        Public Const ShId As String = "ShId"
        Public Const FinYear As String = "FinYear"
        Public Const qtr_id As String = "qtr_id"
        Public Const StoreLinkingSearchCriteria As String = "StoreLinkingSearchCriteria"

        ' Public Const DepotCode As String = "DepotCode"
        Public Const BD_PROLEADId As String = "BD_PROLEADId"
        Public Const ImageUploadId As String = "ImageUploadId"
        Public Const ProjectPath As String = "ProjectPath"
        Public Const ParentId As String = "ParentId"
        Public Const C1IndentHdrId As String = "C1IndentHdrId"
        Public Const SkuCode As String = "SkuCode"
        Public Const AcademyCode As String = "AcademyCode"
        Public Const BatchSrl As String = "BatchSrl"
        Public Const ModuleCode As String = "ModuleCode"
        Public Const ExpenseHeaderId As String = "ExpenseHeaderId"
        Public Const ExpenseStatus As String = "ExpenseStatus"

        'Added by Beni
        Public Const LeadID As String = "LeadID"
        Public Const NavInfo As String = "NavInfo"
        Public Const ActivityID As String = "ActivityID"
        Public Const LeadListSearchCriteria As String = "LeadListSearchCriteria"
        Public Const LeadFollowUpSearchCriteria As String = "LeadFollowUpSearchCriteria"
        Public Const LeadAssignmentSearchCriteria As String = "LeadAssignmentSearchCriteria"
        Public Const CompanyDetailsSearchCriteria As String = "CompanyDetailsSearchCriteria"
        Public Const PartnerDetailsSearchCriteria As String = "PartnerDetailsSearchCriteria"
        Public Const SamplingID As String = "SamplingID"
        Public Const UpCommingLeadFollowUpSearchCriteria As String = "UpCommingLeadFollowUpSearchCriteria"
        Public Const PrevPage As String = "PrevPage"
        Public Const MobileMessageId As String = "MobileMessageId"
        Public Const Territory_Code As String = "Terr"

        Public Const QmisInfo As String = "QmisInfo"

        Public Const Region As String = "Region"
        Public Const SearchDate As String = "SearchDate"
        Public Const MTD_YTD As String = "MTD_YTD"
        Public Const Fin_Yr As String = "Fin_Yr"
        Public Const Fin_Date As String = "Fin_Date"

        Public Const ProdCatgName As String = "ProdCatgName"
        Public Const ProdBrandName As String = "ProdBrandName"

        Public Const Territory_Name As String = "Territory_Name"
        Public Const DealerName As String = "DealerName"

        Public Const MdmDealerID As String = "MdmDealerID"
        Public Const MappingSearchCriteria As String = "MappingSearchCriteria"
        Public Const LinkedDealerSearchCriteria As String = "LinkedDealerSearchCriteria"
        Public Const NonHotlistDealerSearchCriteria As String = "NonHotlistDealerSearchCriteria"


        Public Const DealerCat As String = "DealerCat"
        Public Const BookingID As String = "BookingID"
        Public Const Subdealercode As String = "Subdealercode"
        Public Const SubdealerSearchInfo As String = "SubdealerSearchInfo"
        Public Const TerrCode As String = "TerrCode"

        Public Const PlanYear As String = "PlanYear"
        Public Const PlanMonth As String = "PlanMonth"
        Public Const ProdCode As String = "ProdCode"
        Public Const ShadeCode As String = "ShadeCode"

        Public Const DiscretionaryHitApprovalSearchCriteria As String = "DiscretionaryHitApprovalSearchCriteria"
        Public Const SA As String = "SA"
        Public Const SAName As String = "SAName"

        Public Const DistributorId As String = "DistributorId"

        Public Const EzetapKycDealerSearchInfo As String = "EzetapKycDealerSearchInfo"
        Public Const OsRecoveryDepotSearchInfo As String = "OsRecoveryDepotSearchInfo"
        Public Const OsRecoveryDealerSearchInfo As String = "OsRecoveryDealerSearchInfo"
        Public Const CardDealerTargetSearchInfo As String = "CardDealerTargetSearchInfo"
        Public Const CardDealerLastHourSearchInfo As String = "CardDealerLastHourSearchInfo"
        Public Const ADNominationSearchInfo As String = "ADNominationSearchInfo"
        Public Const ADNominationSearchInfo1819 As String = "ADNominationSearchInfo1819"
        Public Const ADNominationSearchInfo1920 As String = "ADNominationSearchInfo1920"
        Public Const PuttyMashupSearchInfo As String = "PuttyMashupSearchInfo"

        Public Const DealerVisitHistorySearchInfo As String = "DealerVisitHistorySearchInfo"

        Public Const GrowthPlanningSearchInfo As String = "GrowthPlanningSearchInfo"
        Public Const NpePrdDefSearchInfo As String = "NpePrdDefSearchInfo"
        Public Const NpePackDefSearchInfo As String = "NpePackDefSearchInfo"
        Public Const NpeDealerSaleEstimationSearchInfo As String = "NpeDealerSaleEstimationSearchInfo"
        Public Const CardDealerTargetSearchInfo_RSM As String = "CardDealerTargetSearchInfo_RSM"
        Public Const CardDealerApprovedPersonDetailsEntity As String = "CardDealerApprovedPersonDetailsEntity"
        Public Const PMGGenerationSummaryEntity As String = "PMGGenerationSummaryEntity"
        Public Const CardDealerSilkenNightNominationEntryEntity As String = "CardDealerSilkenNightNominationEntryEntity"
        Public Const CGCTripTravellerEntity As String = "CGCTripTravellerEntity"

        Public Const CN59SchemeSearchInfo As String = "CN59SchemeSearchInfo"
        Public Const RedemptionSearchInfo As String = "RedemptionSearchInfo"
        Public Const PCARSMApprovalSearchInfo As String = "PCARSMApprovalSearchInfo"


        Public Const LongArmSalesForceInfo As String = "LongArmSalesForceInfo"

        Public Const CN59rdmSearchInfo As String = "CN59rdmSearchInfo"
        Public Const RdmSearchInfo As String = "RdmSearchInfo"

        Public Const JourneyPlanningAppSearchInfo As String = "JourneyPlanningAppSearchInfo"
        Public Const AtrDealerStatusSearchInfo As String = "AtrDealerStatusSearchInfo"
        Public Const ActiveDealerSearchInfo As String = "ActiveDealerSearchInfo"

        Public Const AtrDealerSearchInfo As String = "AtrDealerSearchInfo"
        Public Const DealerNomSearchInfo As String = "DealerNomSearchInfo"
        Public Const DealerCreationSearchInfo As String = "DealerCreationSearchInfo"
        Public Const MyAwaazDlrSearchInfo As String = "MyAwaazDlrSearchInfo"
        Public Const MyAwaazSlsSearchInfo As String = "MyAwaazSlsSearchInfo"

        Public Const LegalOSCourierSearchInfo As String = "LegalOSCourierSearchInfo"
        Public Const LegalOSStatusUpdateSearchInfo As String = "LegalOSStatusUpdateSearchInfo"

        Public Const BJNDepotCode As String = "BJNDepotCode"
        Public Const ProductGroup As String = "ProductGroup"
        Public Const MonthCode As String = "MonthCode"
        Public Const YearCode As String = "YearCode"

        Public Const Sales_Catg As String = "Sales_Catg"
        Public Const ModuleName As String = "ModuleName"
        Public Const ModuleTypeDesc As String = "ModuleTypeDesc"

        Public Const ExclusiveGlamourSearchInfo As String = "ExclusiveGlamourSearchInfo"
        Public Const LeadPreviewHeaderInfo As String = "LeadPreviewHeaderInfo"

        Public Const ProdCatg As String = "ProdCatg"
        Public Const ProdBrand As String = "ProdBrand"

        Public Const SchemeType As String = "H"
        Public Const ActiveCovidInsuranceSearchInfo As String = "ActiveCovidInsuranceSearchInfo"
        Public Const SanitationRequisitionList As String = "SanitationRequisitionList"
        Public Const FocusDistrictTargetSearchInfo As String = "FocusDistrictTargetSearchInfo"
        Public Const KeyContractorAllocationSearchInfo As String = "KeyContractorAllocationSearchInfo"

        Public Const IdeaLeadID As String = "IdeaLeadID"
        Public Const LeadFollowupSearch As String = "LeadFollowupSearch"
        Public Const SiteCode As String = "SiteCode"
        Public Const RecruitID As String = "RecruitID"
        Public Const Urban_Unicorn_ID As String = "Urban_Unicorn_ID"
        Public Const ClusterID As String = "ClusterID"

        Public Const Scheme_ID As String = "SchemeID"
        Public Const UnicornDealerNomSearchInfo As String = "UnicornDealerNomSearchInfo"
        Public Const UBBDealerNomSearchInfo As String = "UBBDealerNomSearchInfo"
        Public Const IdeaReOrderSearchInfo As String = "IdeaReOrderSearchInfo"

        Public Const DealerShiftSearchInfo As String = "DealerShiftSearchInfo"
        Public Const RMAApprovalSearch As String = "RMAApprovalSearch"
        Public Const RMAApprovalSearchCNF As String = "RMAApprovalSearchCNF"
        Public Const RMADetailsReportSearch As String = "RMADetailsReportSearch"
        Public Const UrbanMeetExpenseHoApprovalSearchCriteria As String = "UrbanMeetExpenseHoApprovalSearchCriteria"
        Public Const SampleApprovalSearchas As String = "SampleApprovalSearch"
        Public Const SampleApprovalSearch As String = "SampleApprovalSearch"
        Public Const SampleProjectSearch As String = "SampleProjectSearch"
    End Class


    Public Class GeneralMessages
        Public Const SaveSuccess As String = "Record Saved Successfully"
        Public Const UpdateSuccess As String = "Record Updated Successfully"
        Public Const btnUpdate As String = "Update"
        Public Const btnSubmit As String = "Submit"
        Public Const AddNew As String = "New"
        Public Const GenCode As String = "GenCode"
        Public Const Submit As String = "Submit"
        Public Const ProjectCode As String = "ProjectCode"
        Public Const btnDelete As String = "Delete"
        Public Const Back As String = "Back"
        Public Const btnNexts As String = "Next "
    End Class
    Public Class ExpModules
        'Declared are the Exception module object
        Public Const UnauthorisedAccess As String = "You are not authorised to view this page"
        Public Const CertificatePrint As String = "Certificate Print"
        Public Const UserEntry As String = "User Entry/Update"
        Public Const TransportError As String = "A transport-level error"
    End Class
    Public Class ErrorMessages
        Public Const DatabaseConnectionError As String = "Could not Establish Connection with the Database.Contact Database Administrator."
        Public Const GeneralError As String = "An error has ocurred.Contact Administrator."
        Public Const DatabaseConnectionBreak As String = "Connection with the Database has broken.Contact System Administrator."

        Public Const UserNotActiveMessage As String = "Your account is currently Inactive. Please contact Administrator."
        Public Const InvalidLoginMessage As String = "Enter valid User Id/Password."
        Public Const ErrorCreateFolder As String = "Error occured while creating a folder."
        Public Const ErrorPopulateCity As String = "Error occured while populating the city."
        Public Const ErrorPopulateProjectType As String = "Error occured while populating the Project Type."
        Public Const ErrorLandCategory As String = "Error occured while populating Land Category."
        Public Const ErrorProjectStatus As String = "Error occured while populating Project Status."
        Public Const ErrorProjectMasterDetail As String = "Error occured while populating Project Master Detail."
        Public Const ErrorBindingGrid As String = "Error occured while Binding Grid values."


        Public Const ErrorPopulateLocation As String = "Error occured while Populating Project List Location."
        Public Const ErrorLoadingPage As String = "Error occured while loading the page."
        Public Const ErrorPopulateLegalchklist As String = "Error occured while Populating Legal Check List."
        Public Const ErrorPopulateAcquisitionchklist As String = "Error occured while acquisition Legal Check List."
        Public Const ErrorPopulateIssueDetails As String = "Error occured while populating issue details."
        Public Const ErrorPopulateActionByDetails As String = "Error occured while populating action by details."

        Public Const ErrorPopulateVendorName As String = "Error occured while populating vendor name."
        Public Const ErrorPopulateExtentUOM As String = "Error occured while populating Extent UOM."
        Public Const ErrorPopulateLandOwner As String = "Error occured while populating Land Owner."

        Public Const ErrorGridUpdate As String = "Error occured while Updating the grid row."
        Public Const ErrorGriddelete As String = "Error occured while deleting the grid row."
        Public Const ErrorPlotDetails As String = "Error occured while Populating Plot details."

        Public Const ErrorExporttoExcel As String = "Error occured while Exporting to excel."
        Public Const ErrorPopulateParentDoc As String = "Error occured while populating parent document."
        Public Const ErrorPopulatechecklist As String = "Error occured while populating check list."

        Public Const ErrorPopulateProjectPricing As String = "Error occured while populating project pricing."

        Public Const ErrorProjectPricingInsert As String = "Error occured while populating project pricing Insert."
        Public Const ErrorProjectLinkDocuments As String = "Error occured while populating project link documents."

        Public Const ErrorPopulatePdocs As String = "Error occured while populating project plot documents."
        Public Const FileUploadError As String = "File Upload Error. Given Read and Write Permission in Document Folder."
        Public Const Filenotfound As String = "File not Found in Path."
        Public Const ErrorFileDownloadDisplay As String = "Error occured while file download."
        Public Const ErrorPopulateCostGroup As String = "Error occured while populating cost group."
        Public Const ErrorOrderCreating As String = "Error occured while Creating an Order."
        Public Const ErrorPurchaseOrderApprove As String = "Error occured while Approve an Purchase Order."

        Public Const ErrorPurchaseOrderCreating As String = "Error occured while Creating a Purchase Order."
        Public Const ErrorAnnexureCrating As String = "Error occured while Creating a Purchase Order Annexure."
        Public Const ErrorPurchaseOrderAmending As String = "Error occured while Amending an Purchase Order."
        Public Const ErrorPurchaseOrderDeleteing As String = "Error occured while Deleting an Purchase Order."
        Public Const ErrorPurchaseOrderUpdating As String = "Error occured while Updating an Purchase Order."
        Public Const ErrorMtlRcptApprove As String = "Error occured while Approving Material Recipt."
        Public Const ErrorTripSheetCreating As String = "Error occured while Creating an Trip Sheet."
        Public Const ErrorTripSheetCollection As String = "Error occured while Collection Trip Sheet."
        Public Const ErrorDeleteing As String = "Error occured while Deleting."

        Public Const ErrorAdviceCreating As String = "Error occured while Creating an Advice."
        Public Const ErrorApprove As String = "Error occured while Approving."
        Public Const ErrorUpdate As String = "Error occured while Updating."

        Public Const InvalidSchemeCode As String = "Scheme Code already exists"

        Public Const Depotnotfound As String = "Depot Not Available"
        Public Const schemenotfound As String = "Scheme Not Available"
        Public Const itemnotfound As String = "Item Not Available"
        Public Const ErrorDepotRegion As String = "Error occured while populating depot"

    End Class
    Public Class AjaxServices
        Public Const Status As String = "Status"
        Public Const UserId As String = "UserID"
        Public Const ChangePassword As String = "ChangePassword"
        Public Const UserGroup As String = "UserGroup"
        Public Const FinYear As String = "FinYear"
        Public Const SerialControl As String = "SerialControl"
        Public Const MenuCode As String = "MenuCode"
        Public Const LovDetailsCode As String = "LovDetailsCode"
        Public Const LovMasterType As String = "LovMasterType"
        Public Const WorkFlow As String = "WorkFlow"
        Public Const ChangePasswordLink As String = "ChangePasswordLink"
        Public Const UserGroupId As String = "GetUserId"

    End Class

    Public Enum Roles As Integer
        None = 0
        Administrator = 1
    End Enum


    Public Class FileExtension
        'File Extension constant to retreive image
        Public Const TXT As String = "TXT"
        Public Const DOC As String = "DOC"
        Public Const DOCX As String = "DOCX"
        Public Const XLS As String = "XLS"
        Public Const XLSX As String = "XLSX"
        Public Const PPT As String = "PPT"
        Public Const PPTX As String = "PPTX"
        Public Const PPS As String = "PPS"
        Public Const PPSX As String = "PPSX"
        Public Const HTM As String = "HTM"
        Public Const HTML As String = "HTML"
        Public Const PDF As String = "PDF"
        Public Const JPG As String = "JPG"
        Public Const JPEG As String = "JPEG"
        Public Const GIF As String = "GIF"
        Public Const TIF As String = "TIF"
        Public Const SWF As String = "SWF"
    End Class

    Public Class ContentType
        Public Const Excel As String = "application/vnd.ms-excel"
        Public Const PowerPoint As String = "application/vnd.ms-powerpoint"
        Public Const Text As String = "text/plain"
        Public Const Word As String = "application/msword"
        Public Const PDF As String = "application/octet-stream"
        Public Const JPEG As String = "image/jpeg"
        Public Const GIF As String = "image/gif"
        Public Const TIF As String = "image/tiff"
        Public Const SWF As String = "application/x-shockwave-flash"
        Public Const HTML As String = "text/html"
    End Class

    Public Class UserPrivilegesType
        Public Const Read As String = "R"
        Public Const Add As String = "A"
        Public Const Edit As String = "E"
        Public Const Delete As String = "D"
        Public Const Print As String = "P"
        Public Const Approval As String = "AP"
    End Class

    Public Class UserFormAccess
        Public Const SO As String = "SO"
        Public Const ASM As String = "ASM"
        Public Const BM As String = "BM"
        Public Const DEPOT As String = "DEPOT"
        Public Const HO As String = "HO"
        Public Const HO_EXECUTIVE As String = "HO-EXECUTIVE"
        Public Const HO_PROJECT As String = "HO-PROJECT"
        Public Const RSM As String = "RSM"
        Public Const SM As String = "SM"
        Public Const SYSADMIN As String = "SYSADMIN"
        Public Const TerritoryOfficer As String = "TO"
        Public Const VENDOR As String = "VENDOR"
        Public Const SS As String = "SS"

        Public Const PREVIEW As String = "PREVIEW"
        Public Const PREVIEW_EMP As String = "PREVIEW-EMP"
    End Class

    Public Class StoreProcedures
        Public Const Preview_Form_Report As String = "Preview_Form_Report"

        'Created by Beni On 03/09/2014
        Public Const Prolinks_Preview_Form_Report As String = "Prolinks_Preview_Form_Report"

        Public Const HP_Preview_Form_Report As String = "HP_Preview_Form_Report"



        'Public Const GetAllTableNames As String = "GetallTablesFromDB"
        'Public Const GetAllColumnNames As String = "GetallColumnsFromDB"
        'Public Const ExportData_Excel As String = "ExportData_Excel"

        ''Excel_Parameter_MSTR Stored Procedure
        'Public Const Excel_Parameter_MSTR_Insert As String = "Excel_Parameter_MSTR_Insert"
        'Public Const Excel_Parameter_MSTR_Delete As String = "Excel_Parameter_MSTR_Delete"
        'Public Const Excel_Parameter_ReportName_Get As String = "Excel_Parameter_ReportName_Get"
        'Public Const Excel_Parameter_ReportUpdate_GetItem As String = "Excel_Parameter_ReportUpdate_GetItem"
        'Public Const Excel_Parameter_ReportItem As String = "Excel_Parameter_ReportItem"

    End Class

    Public Class TableNames
        'Dim i As Integer

        Public Const ExcelParameterMSTRTable As String = "Excel_Parameter_MSTR"


    End Class

    Public Class ReportDatasetTableName
        Public Const Preview_Form_DT As String = "Preview_Form_DT"
        'Created by Deepak On 03/09/2014
        Public Const Prolinks_Preview_Form_DT As String = "Prolinks_Preview_Form_DT"
        Public Const HP_Preview_Form_DT As String = "HP_Preview_Form_DT"

        ' Must match Crystal Database Fields names in Sampling_CrystalReport.rpt
        ' SP Tables(0) = header, SP Tables(1) = details
        Public Const Sampling_Print_Hdr As String = "HeaderTable"
        Public Const Sampling_Print_Dtls As String = "DetailsTable"

        'Public Const dtForm16B As String = "dtForm16B"
        'Public Const dtForm12BA As String = "dtForm12BA"
        'Public Const dtTaxDeductionDetails As String = "dtTaxDeductionDetails"
        'Public Const dtPaySlip As String = "dtPaySlip"

    End Class

    Public Class ReportView

        Public Const ReportFileLoc As String = "CrystalReport_Templates"

    End Class

    Public Class ReportName
        Public Const PreviewFormReport As String = "\PreviewFormReport.rpt"
        'Public Const Form16_PartB_ReportTemplate As String = "\Form16_PartB_ReportTemplate.rpt"
        'Public Const InvestmentUpdate1314_ReportTemplate As String = "\InvestmentUpdate1314_ReportTemplate.rpt"
        'Public Const Form12BA_ReportTemplate As String = "\Form12BA_ReportTemplate.rpt"
        'Public Const TaxDeductionDetails_ReportTemplate As String = "\TaxDeductionDetails_ReportTemplate.rpt"
        'Public Const PaySlip_ReportTemplate As String = "\PaySlip.rpt"
        Public Const Outstanding_Legal_Notice_ReportTemplate As String = "/LegalCaseNotice1.rpt"
        Public Const Outstanding_Legal_Notice_ReportTemplate2 As String = "/LegalCaseNotice2.rpt"
        Public Const Outstanding_Legal_Notice_ReportTemplateP As String = "/LegalCaseNotice1P.rpt"
        Public Const Outstanding_Legal_Notice_ReportTemplate2P As String = "/LegalCaseNotice2P.rpt"
        Public Const Outstanding_Legal_Notice_ReportTemplatePW As String = "/LegalCaseNotice1PW.rpt"
        Public Const Outstanding_Legal_Notice_ReportTemplate2PW As String = "/LegalCaseNotice2PW.rpt"
        Public Const Outstanding_Legal_Section138_ReportTemplate As String = "/LegalCaseSection138Notice.rpt"
        Public Const Outstanding_Legal_Section138_ReportTemplateP As String = "/LegalCaseSection138NoticeP.rpt"
        Public Const Outstanding_Legal_Section138_ReportTemplatePW As String = "/LegalCaseSection138NoticePW.rpt"
        Public Const Swaabhiman_Loan_Revenues As String = "/Swaabhiman_Loan_Revenues.rpt"
        Public Const Ad_Nomination_Document As String = "/Ad_Nomination_Document.rpt"
        Public Const Md_Nomination_Document As String = "/Md_Nomination_Document.rpt"

        Public Const All_Gurd_Pu_Suprime_Plus As String = "/AllGurdPuSuprimePlusWarrantyCertificate.rpt"
        Public Const All_Gurd_Pu_Suprime As String = "/AllGurdPuSuprimeWarrantyCertificate.rpt"
        Public Const All_Gurd_Advanced_Plus As String = "/AllGurdAdvancedPlusWarrantyCertificate.rpt"
        Public Const All_Gurd_Advanced As String = "/AllGurdAdvancedWarrantyCertificate.rpt"
        Public Const All_Gurd_Prime As String = "/AllGurdPuAdvancedPlusWarrantyCertificate.rpt"
        Public Const All_Gurd_Regular As String = "/AllGurdRegularWarrantyCertificate.rpt"
        Public Const Champ_Gurd_Prime As String = "/ChampGurdPrimeWarrantyCertificate.rpt"
        Public Const Champ_Gurd_Regular As String = "/ChampGurdRegularWarrantyCertificate.rpt"
        Public Const Dust_Gurd_Advanced As String = "/DustGurdAdvancedWarrantyCertificate.rpt"
        Public Const Dust_Gurd_Prime As String = "/DustGurdPrimeWarrantyCertificate.rpt"
        Public Const Dust_Gurd_Regular As String = "/DustGurdRegularWarrantyCertificate.rpt"
        Public Const Tech_Gurd_Pu_Suprime_Plus As String = "/TechGurdPuSuprimePlusWarrantyCertificate.rpt"
        Public Const Tech_Gurd_Pu_Suprime As String = "/TechGurdPuSuprimeWarrantyCertificate.rpt"
        Public Const Tech_Gurd_Advanced_Plus As String = "/TechGurdAdvancedPlusWarrantyCertificate.rpt"
        Public Const Tech_Gurd_Advanced As String = "/TechGurdAdvancedWarrantyCertificate.rpt"
        Public Const Tech_Gurd_Prime As String = "/TechGurdPrimeWarrantyCertificate.rpt"
        Public Const Tech_Gurd_Regular As String = "/TechGurdRegularWarrantyCertificate.rpt"
        Public Const Wall_Gurd_Walmasta_Glow As String = "/WallGurdWalmastaGlowWarrantyCertificate.rpt"
        Public Const Wall_Gurd_Walmasta_Lite As String = "/WallGurdWalmastaLiteWarrantyCertificate.rpt"
        Public Const Wall_Gurd_Walmasta_Xp As String = "/WallGurdWalmastaXpWarrantyCertificate.rpt"
        Public Const Wall_Gurd_Walmasta As String = "/WallGurdWalmastaWarrantyCertificate.rpt"

        Public Const Weather_Gurd_Prime As String = "/WeatherGurdPrimeWarrantyCertificate.rpt"
        Public Const Weather_Gurd_Regular As String = "/WeatherGurdRegularWarrantyCertificate.rpt"

        Public Const loyalty_dlr_nomination As String = "CrystalReport_Templates/Agreement_newReport.rpt"
        Public Const mbo_loyalty_dlr_nomination As String = "CrystalReport_Templates/Agreement_MBO_LoyaltyDlrNomination.rpt"
        Public Const GCP_retailer_program_dlr_nomination As String = "CrystalReport_Templates/Agreement_GCP_Retailer_Program.rpt"

        Public Const exclusive_agreement_complete As String = "CrystalReport_Templates/Exclusive_Agreement_Complete.rpt"
        Public Const exclusive_agreement_machine As String = "CrystalReport_Templates/Exclusive_Agreement_Machine.rpt"
        Public Const sgc_cover_letter_rpt As String = "/rptSgcCoverLetter.rpt"

        Public Const scheme_maximiser_report As String = "CrystalReport_Templates/SchemeMaximiser_details_report.rpt"
        Public Const SamplingCrystalReport As String = "\Sampling_CrystalReport.rpt"
    End Class

    Public Class ReportCase
        Public Const PreviewForm_Case As String = "PreviewForm_Case"
        Public Const SamplingPrintCase As String = "SamplingPrintCase"
        'Public Const Form16_PartB_Report As String = "Form16_PartB_Report"
        'Public Const Form12BA_Report As String = "Form12BA_Report"
        'Public Const TaxDeductionDetails_Report As String = "TaxDeductionDetails_Report"
        'Public Const PaySlip_Report As String = "PaySlip_Report"

    End Class

    'Created by Rajesh Daniel on 10/11/2008
    Public Class DatabaseDbTypes
        Public Const DateTime As String = "DateTime"
        Public Const SqlDateTime As String = "SqlDateTime"
        Public Const UInt64 As String = "UInt64"
        Public Const UInt32 As String = "UInt32"
        Public Const UInt16 As String = "UInt16"
        Public Const [Decimal] As String = "Decimal"
        Public Const [Double] As String = "Double"
        Public Const [String] As String = "String"
        Public Const Int64 As String = "Int64"
        Public Const Int32 As String = "Int32"
        Public Const Int16 As String = "Int16"
    End Class
    'Created by Rajesh Daniel on 10/11/2008
    Public Class MinimunValues
        'Public Const MinStringValue As String = "''"
        'Public Const MinDataTimeValueAlt As String = "01/01/0001 12:00:00 AM"
        'Public Const MinDataTimeValue As String = "1/1/0001 12:00:00 AM"
        'Public Const MinInt32Value As String = "-2147483648"
        'Public Const MinInt32ValueAlt As String = "0"
    End Class
    'Created by Rajesh Daniel on 10/11/2008
    Public Class Parameters
        'Public Const OutParameter1 As String = "@mthgenid"
        'Public Const OutParameter2 As String = "@OutputParameter2"
        'Public Const OutParameter3 As String = "@OutputParameter3"
        'Public Const OutParameter4 As String = "@OutputParameter4"

    End Class
    Public Enum BudgetFixationResetTypeCode
        terr_creation
        terr_reallocation
        phasing_depot
        target_depot
        tgtter_depot
        target_terr
    End Enum

    Public Enum LeadStatus
        [New]
        Won
        Lost
    End Enum
End Class

