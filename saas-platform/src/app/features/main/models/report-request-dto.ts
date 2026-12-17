import { ContractRequestStatus } from "../../../shared/models/contract-requet-status";

export interface ReportRequestDto{
  requestId: number,
  title: string,
  scope: string,
  credentials: string,
  url: string,
  deadline: string,
  status: ContractRequestStatus
}
