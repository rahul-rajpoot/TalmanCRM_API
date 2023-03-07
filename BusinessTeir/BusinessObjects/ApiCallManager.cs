//using EntityModel.JsonModels;
using EntityModel.Models;
using NodaTime;
using NodaTime.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace BusinessTeir.BusinessObjects
{
    //public class ApiCallManager : RootManager
    //{
    //    private int[] deliverystage = new int[] { 4, 5 };
    //    private int[] pickupstage = new int[] { 0, 1, 2 };

    //    //public void GetLogin(LoginModel login)
    //    //{
    //    //    var requestJson = JsonConvert.SerializeObject(login);
    //    //    var client = new RestClient();
    //    //    StringBuilder fullUrl = new StringBuilder();
    //    //    fullUrl.Append("https://demo.omnix.com.au/v6mobile").Append("/login.itg");
    //    //    RestRequest apiRequest = new RestRequest(fullUrl.ToString(), Method.Post);
    //    //    apiRequest.AddHeader("Content-Type", "application/json");
    //    //    apiRequest.AddJsonBody(requestJson);

    //    //    // var response = client.Execute(request)
    //    //    //IRestResponse response = client.Execute(apiRequest);
    //    //    //RouteResponseModel routresponce = JsonConvert.DeserializeObject<RouteResponseModel>(response.Content);
    //    //    //return routresponce;
    //    //    // GetCarrierDriverRepository().Create(carrierdriver);
    //    //}

    //    //public object LoginCheck(LoginModel log)
    //    //{
    //    //    try
    //    //    {
    //    //        string requestJson = JsonConvert.SerializeObject(log);
    //    //        var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://demo.omnix.com.au/v6mobile" + "/login.itg");
    //    //        httpWebRequest.ContentType = "application/json";
    //    //        httpWebRequest.Method = "POST";

    //    //        using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
    //    //        {
    //    //            string json = requestJson;

    //    //            streamWriter.Write(json);
    //    //        }

    //    //        httpWebRequest.Headers["contentType"] = "application/json";
    //    //        var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
    //    //        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
    //    //        {
    //    //            var result = streamReader.ReadToEnd();
    //    //            if (!result.StartsWith("{\"error\":"))
    //    //            {
    //    //                LoginResponseModel loginResponse = JsonConvert.DeserializeObject<LoginResponseModel>(result);
    //    //            }

    //    //        }

    //    //    }
    //    //    catch (Exception ex)
    //    //    {
    //    //    }
    //    //    return null;
    //    //}
        
    //    public object TaskAssign()
    //    {
    //        return null;
    //    }
    //    public MobileAppDataRoot TaskUpdate(TaskReceiveModel tsk)
    //    {
    //        /*
    //         * Consignment Stages
    //         * 0 => New
    //         * 1 => Allocated
    //         * 2 => Accepted
    //         * 3 =>Picked Up
    //         * 4 => In Transit
    //         * 5 => Onboard for Delivery         
    //         */

    //        /*
    //         * Task Stages
    //         * 5 => Deallocated
    //         * 30 => Rejected
    //         * 60 => Completed
    //         */

    //        //get driver and carrier details
    //        //Oxvdrivr driver = GetOxvdrivrRepository().Get(tsk.userInfo.driver);
    //        //Oxvshede carrier = GetOxvshedeRepository().GetByDriverCode(tsk.userInfo.driver);
    //        //Oxvveche vehicle = GetOxvvecheRepository().Get(carrier.FleetNo);
    //        int nullq = 0;
    //        List<Itmtaskc> tasksList = (GetItmTaskcRepository().TasksByCarrierId(Convert.ToInt32(tsk.userInfo.carrierId))) ?? new List<Itmtaskc>();
    //        List<Oxcconne> consignmentsListNotInTaskYet = (GetOxcconneRepository().ConsignmentNotInTaskYet(tasksList.Select(s => s.JobDocNo).ToList(), tsk.userInfo.carrierId)) ?? new List<Oxcconne>();
    //        List<Oxciteme> itms = GetOxcitemeRepository().GetItems(consignmentsListNotInTaskYet.Select(s => s.DocNo).ToList());
    //        List<Jobtracking> jobtrackingList = GetJobTrackingRepository().GetJobs(consignmentsListNotInTaskYet.Select(s => s.DocNo).ToList());
    //        List<Oxccpale> palltes = GetOxccpaleRepository().GetPallets(consignmentsListNotInTaskYet.Select(s => s.DocNo).ToList());
    //        List<Oxcmfste> manifestList = GetOxcmfsteRepository().GetManifestByNo(consignmentsListNotInTaskYet.Select(x => x.ManNo).Distinct().ToList());
    //        List<Itmtaskc> taskcreate = new List<Itmtaskc>();

    //        List<Itmtaskc> createdMenifestTasks = CreateTaskForManifests(manifestList);
    //        tasksList.AddRange(createdMenifestTasks);
    //        List<Itmtaskc> createdConsignmentTasks = GetItmTaskcRepository().CreateTaskForConsignments(consignmentsListNotInTaskYet, manifestList);
    //        consignmentsListNotInTaskYet.AddRange(GetOxcconneRepository().ConsignmentInTask(tasksList.Select(s => s.JobDocNo).ToList(), tsk.userInfo.carrierId));
    //        itms.AddRange(GetOxcitemeRepository().GetItems(tasksList.Where(s => s.TaskType != "MPC").Select(s => Convert.ToInt32(s.JobDocNo)).ToList()));
    //        jobtrackingList.AddRange(GetJobTrackingRepository().GetJobs(tasksList.Where(s => s.TaskType != "MPC").Select(s => Convert.ToInt32(s.JobDocNo)).ToList()));
    //        palltes.AddRange(GetOxccpaleRepository().GetPallets(tasksList.Where(s => s.TaskType != "MPC").Select(s => Convert.ToInt32(s.JobDocNo)).ToList()));
    //        manifestList.AddRange(GetOxcmfsteRepository().GetManifestByNo(tasksList.Select(s => (s.RefNo)).ToList()));
    //        tasksList.AddRange(createdConsignmentTasks);

    //        TaskEnvelope taskEnvelope = new TaskEnvelope();
    //        List<Itmtaskc> ChecktasksList = tasksList.Where(s => s.TaskType != "MPC").ToList();
    //        foreach (Itmtaskc ts in ChecktasksList)
    //        {
    //            Task2 tp = BuildTaskForJson(ts);
    //            taskEnvelope.task.Add(tp);

    //            Job jbr = BuildJobForJson(consignmentsListNotInTaskYet, itms, jobtrackingList, palltes, ts);
    //            taskEnvelope.job.Add(jbr);
    //        }

    //        List<Manifest> mrpList = BuildManifestForJson(tasksList, manifestList);
    //        taskEnvelope.man.AddRange(mrpList);

    //        return new MobileAppDataRoot(taskEnvelope);
    //    }

    //    private List<Manifest> BuildManifestForJson(List<Itmtaskc> tasksList, List<Oxcmfste> manifestList)
    //    {
    //        List<Manifest> mrpList = new List<Manifest>();
    //        var manlist = tasksList.Select(x => x.ManifestId).Distinct().ToList();
    //        if (manlist == null || manlist.Count == 0) return mrpList;

    //        foreach (var man in manlist)
    //        {
    //            Manifest mrp = new Manifest();
    //            mrp.date = 0;
    //            mrp.taskIdList = tasksList.Where(x => x.ManifestId == man.Value).Select(x => x.DocNo).ToList();
    //            mrp.refNo = tasksList.Where(x => x.ManifestId == man.Value).Select(x => x.RefNo).FirstOrDefault();
    //            mrp.stage = tasksList.Where(x => x.ManifestId == man.Value).Select(x => x.StageNum).FirstOrDefault();
    //            mrp.from = manifestList.Where(x => x.DocNo == man.Value).Select(x => x.FromLoc).FirstOrDefault();
    //            mrp.to = manifestList.Where(x => x.DocNo == man.Value).Select(x => x.ToLoc).FirstOrDefault();
    //            mrp.docNo = tasksList.Where(x => x.ManifestId == man.Value).Select(x => x.ManifestId).FirstOrDefault();
    //            mrp.type = tasksList.Where(x => x.ManifestId == man.Value && x.Complete == "N").Select(x => x.TaskType).FirstOrDefault();
    //            mrp.fileList = null;

    //            mrpList.Add(mrp);
    //        }
    //        return mrpList;
    //    }

    //    private Job BuildJobForJson(List<Oxcconne> consignmentsListNotInTaskYet, List<Oxciteme> itms, List<Jobtracking> jobtrackingList, List<Oxccpale> palltes, Itmtaskc ts)
    //    {
    //        var jsonString = Newtonsoft.Json.JsonConvert.SerializeObject(consignmentsListNotInTaskYet);
    //        var service = GetOxcSertrRepository().Get(consignmentsListNotInTaskYet.Where(x => x.DocNo == ts.JobDocNo).Select(x => x.Service).First());
    //        var Job = GetOxcjobtRepository().Get(consignmentsListNotInTaskYet.Where(x => x.DocNo == ts.JobDocNo).Select(x => x.JobType).FirstOrDefault());

    //        // job Response
    //        Job jbr = new Job();
    //        var pallet = palltes.Where(s => s.ConDocNo == ts.JobDocNo).FirstOrDefault();
    //        jbr.refNo = ts.RefNo;
    //        if (service != null)
    //        {
    //            jbr.serviceType.code = service.ServiceType;
    //            jbr.serviceType.desc = service.Description;
    //        }
    //        if (Job != null)
    //        {
    //            JobType job = new JobType()
    //            {
    //                code = Job.JobType,
    //                desc = Job.Description,
    //            };
    //            jbr.jobType = job;
    //        }
    //        jbr.dg = false;
    //        jbr.notes = null;
    //        jbr.eventList = null;
    //        jbr.pickupRequired = false;
    //        jbr.description = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.DocDesc).FirstOrDefault();
    //        jbr.customerCode = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.CustCode).FirstOrDefault();
    //        jbr.reqServices = null;
    //        jbr.manNo = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.ManNo).FirstOrDefault();
    //        jbr.returnToDepot = false;
    //        jbr.deliveryRequired = false;
    //        jbr.fileList = null;
    //        jbr.trackingItems = null;
    //        jbr.isFutile = false;
    //        jbr.docNo = ts.JobDocNo;
    //        jbr.customerName = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.RecName).FirstOrDefault();
    //        jbr.containerNumber = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.ContainerId).FirstOrDefault().ToString();
    //        jbr.stage = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.StageNum).FirstOrDefault();
    //        Sender sender = new Sender()
    //        {

    //            address = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.SAddress1).FirstOrDefault(),
    //            postcode = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.SendPostCode).FirstOrDefault(),
    //            suburb = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.SendState).FirstOrDefault(),
    //            state = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.SendState).FirstOrDefault(),

    //        };
    //        jbr.sender = sender;
    //        Receiver reeiver = new Receiver()
    //        {
    //            address = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.RAddress1).FirstOrDefault(),
    //            postcode = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.RecPostCode).FirstOrDefault(),
    //            suburb = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.RecState).FirstOrDefault(),
    //            state = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.RecState).FirstOrDefault(),
    //        };
    //        jbr.receiver = reeiver;

    //        //PalletData
    //        PalletData pallat = new PalletData()
    //        {
    //            otherDate = pallet.OtherDate,
    //            loscamExchanged = pallet.LoscamExch,
    //            otherReturned = pallet.OtherRet,
    //            loscamOut = pallet.LoscamOut,
    //            chepDehired = pallet.ChepDehired,
    //            loscamReturned = pallet.LoscamRet,
    //            chepExchanged = pallet.ChepExch,
    //            chepReturned = pallet.ChepRet,
    //            otherOut = pallet.OtherOut,
    //            otherDehired = pallet.OtherDehired,
    //            loscamDate = pallet.LoscamDate,
    //            chepOut = pallet.ChepOut,
    //            loscamDehired = pallet.LoscamDehired,
    //            otherExchanged = pallet.OtherExch,
    //            chepDate = pallet.ChepDate,
    //        };
    //        jbr.palletData = pallat;
    //        var notes = jobtrackingList.Where(s => s.Eventtype == "DriverNotes").ToList();
    //        if (notes.Count > 0)
    //        {
    //            foreach (var note in notes)
    //            {
    //                Note no = new Note();
    //                no.time = Convert.ToInt64(note.Eventtime);
    //                no.user = note.User;
    //                no.content = note.Content;

    //                jbr.notes.Add(no);
    //            }
    //        }
    //        List<TrackingItem> trackingItemList = BuildItemTrackingJson(consignmentsListNotInTaskYet, itms, jobtrackingList, ts);
    //        jbr.trackingItems.AddRange(trackingItemList);



    //        // for avaliable service

    //        var aviser = GetOxcUserrRepository().GetServices(consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.CustCode).FirstOrDefault(), consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.Service).FirstOrDefault());
    //        if (aviser != null)
    //        {
    //            foreach (var ser in aviser)
    //            {
    //                AvailService avail = new AvailService()
    //                {
    //                    code = ser.ServiceType,
    //                    rate = ser.Amount,
    //                    serviceId = ser.DocNo,
    //                    desc = ser.Description,
    //                };
    //                jbr.availServices.Add(avail);
    //            }
    //        }
    //        //Requested Service

    //        List<Itgreqservice> requestedServiceList = GetItgReqServicesRepository().GetByConsignmentId(ts.DocNo);
    //        if (requestedServiceList.Count > 0)
    //        {
    //            foreach (var requests in requestedServiceList)
    //            {
    //                ReqService requestedservice = new ReqService()
    //                {
    //                    instanceId = 1,
    //                    code = aviser.Where(s => s.DocNo == requests.UdrId).Select(s => s.Code).FirstOrDefault(),
    //                    flag = "driver",
    //                    rate = aviser.Where(s => s.DocNo == requests.UdrId).Select(s => s.Amount).FirstOrDefault(),
    //                    completeComment = requests.CompleteUserComment,
    //                    comment = requests.AddUserComment,
    //                    serviceId = requests.UdrId,
    //                    complete = 0,
    //                    desc = aviser.Where(s => s.DocNo == requests.UdrId).Select(s => s.Code).FirstOrDefault(),
    //                };
    //            }
    //        }

    //        return jbr;
    //    }

    //    private List<TrackingItem> BuildItemTrackingJson(List<Oxcconne> consignmentsListNotInTaskYet, List<Oxciteme> itms, List<Jobtracking> jobtrackingList, Itmtaskc ts)
    //    {
    //        List<TrackingItem> trackingItemList = new List<TrackingItem>();
    //        var items = itms.Where(s => s.DocNo == ts.JobDocNo).ToList();
    //        foreach (var jb in items)
    //        {
    //            var product = GetIgtlitemeRepository().GetProductDG(jb.ItemCode);
    //            TrackingItem trki = new TrackingItem()
    //            {

    //                dgCode = product.UnNo,
    //                dgClass = product.Class,
    //                palletQty = consignmentsListNotInTaskYet.Where(x => x.RefNo == ts.RefNo).Select(x => x.TotalPallets).FirstOrDefault(),
    //                itemCode = product.ProductCode,
    //                barcodeList = jobtrackingList.Where(s => s.Jobid == jb.DocNo).Select(s => s.Content).ToList(),
    //                weight = jb.TotalWeight,
    //                prodId = product.Id,
    //                productDgInfo = product.Description,
    //                scanCode = jb.ScanCode,
    //                volume = jb.ItemVol,
    //                trackQty = jb.TrackQty,
    //                qty = jb.ItemQty,
    //                packQty = jb.PackQty,
    //                serialized = "",
    //                description = product.Description,
    //                productDescription = product.Description,

    //            };
    //            trackingItemList.Add(trki);
    //        }
    //        return trackingItemList;
    //    }

    //    private Task2 BuildTaskForJson(Itmtaskc ts)
    //    {
    //        Task2 tp = new Task2();
    //        tp.loc = new decimal[] { Convert.ToDecimal(ts.Latitude), Convert.ToDecimal(ts.Longitude) };
    //        tp.taskPlanTime = 0;
    //        tp.dg = false;
    //        tp.jobRefNo = ts.RefNo;
    //        tp.type = ts.TaskType;
    //        tp.@ref = ts.RefNo;
    //        tp.id = ts.DocNo;
    //        tp.state = ts.State;
    //        tp.containerId = ts.ContainerId;
    //        tp.manDocNo = ts.ManifestId;
    //        tp.routeSequence = ts.Seq;
    //        tp.wip = "photo";
    //        tp.estimatedStart = 0;
    //        tp.jobDocNo = ts.JobDocNo;
    //        tp.address = ts.TaskType;
    //        tp.postcode = ts.PostCode;
    //        tp.stage = ts.StageNum;
    //        tp.estimatedFinish = 0;
    //        tp.suburb = "";// if pickup then pickup suburb else delivery suburb
    //        tp.manRefNo = "";// get manifest no
    //        return tp;
    //    }

    //    private List<Itmtaskc> CreateTaskForManifests(List<Oxcmfste> manifestList)
    //    {
    //        List<Itmtaskc> tasksList = new List<Itmtaskc>();
    //        if (manifestList == null) return tasksList;

    //        foreach (Oxcmfste manifest in manifestList)
    //        {
    //            var manifestRecordInTaskTable = tasksList.Where(x => x.RefNo == manifest.ManNo && x.TaskType == "MPC").FirstOrDefault();
    //            if (manifestRecordInTaskTable != null) continue;

    //            Itmtaskc ts = new Itmtaskc()
    //            {
    //                RefNo = manifest.ManNo,
    //                StageNum = 0,
    //                TaskType = "MPC",
    //                Seq = 1,
    //                Complete = "N",
    //                JobDocNo = manifest.DocNo,
    //                TimeAllocated = null,//SystemClock.Instance.InUtc().GetCurrentInstant(),
    //                LocCode = manifest.FromLoc,
    //                LocType = manifest.FromType,
    //                CarrierId = manifest.Carrierid,
    //                ManifestId = manifest.DocNo
    //            };
    //            Itmtaskc createdTask = GetItmTaskcRepository().Create(ts);
    //            tasksList.Add(createdTask);
    //        }
    //        return tasksList;
    //    }
    //}
}
