import { ContractReportStatus } from "../../../shared/models/contract-report-status";
import { ReportRequestDto } from "./report-request-dto";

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
