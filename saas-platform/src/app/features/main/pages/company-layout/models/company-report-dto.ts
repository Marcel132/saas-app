import { ReportRequestDto } from "@features/main/models/report-request-dto";
import { ContractReportStatus } from "@shared/models/contract-report-status";

export interface CompanyReportDto{
  reportId: number,
  assignmentId: number,
  contractId: number,
  title: string,
  reportStatus: ContractReportStatus,
  createdAt: string,
  maxRequests: number,
  requests: ReportRequestDto[]
}
