import {DialogService, DialogController} from 'aurelia-dialog';
import {LogManager, View, autoinject} from "aurelia-framework";
import {ICompany} from "../interfaces/ICompany";
import {CompanyService} from "../services/company-service";
import {RouteConfig, NavigationInstruction, Router} from "aurelia-router";
import {DeleteModal} from "../components/delete-modal";
import {observable} from "aurelia-typed-observable-plugin";


export var log = LogManager.getLogger('app.companies.index');

//https://www.tutorialspoint.com/aurelia/aurelia_dialog.html
@autoinject
export class Index {

  private companies: ICompany[] = [];
  private router: Router;
  @observable private editCompany : ICompany;
  
  constructor(
    private companyService: CompanyService,
    private dialogService: DialogService,
    private controller: DialogController)
  {
    this.controller = controller;
    log.debug('constructor');
  }

  openDeleteModal(company: ICompany) {
    this.dialogService.open( {viewModel: DeleteModal, model: company}).whenClosed(openDialogResult => {
      console.log(openDialogResult);

      // Promise for the result is stored in openDialogResult.closeResult property
      if (!openDialogResult.wasCancelled) {
        this.companyService.delete(company.id).then(response => {
          if (response.status == 204 || response.status == 200) {
            console.log('Deleted');
            this.removeCompany(company);
            //this.router.navigateToRoute("companiesIndex");
          } else {
            log.debug('response', response);
          }
        });
      } else {
        console.log('cancelled');
        log.debug('response', openDialogResult);
      }
        log.debug('response', openDialogResult);
      }).then();
  }
  
  editCompanyCommand(company: ICompany){
    this.editCompany = company;
    console.log(company);
  }
  
  //https://stackoverflow.com/questions/15292278/how-do-i-remove-an-array-item-in-typescript?rq=1
  removeCompany(company: ICompany): void {
    this.companies= this.companies.filter(c => c !== company);
  }
  
  getCompanies(){
    return this.companies;
  }

  getEditCompany(){
    return this.editCompany;
  }
  
  created(owningView: View, myView: View){
    log.debug('created');
  }

  bind(bindingContext: Object, overrideContext: Object){
    log.debug('bind');
  }

  attached(){
    log.debug('attached');
    if(this.companies.length == 0) {
      this.companyService.fetchAll().then(
        jsonData => {
          log.debug('jsonData', jsonData);
          this.companies = jsonData;
        }
      );
    }
    this.getCompanies();
    this.getEditCompany();
  }

  detached(){
    log.debug('detached');
  }

  unbind(){
    log.debug('unbind');
  }
  // ============= Router Events =============
  canActivate(params: any, routerConfig: RouteConfig, navigationInstruction: NavigationInstruction) {
    log.debug('canActivate');
  }

  activate(params: any, routerConfig: RouteConfig, navigationInstruction: NavigationInstruction) {
    log.debug('activate');
  }

  canDeactivate() {
    log.debug('canDeactivate');
  }

  deactivate() {
    log.debug('deactivate');
  }
}
