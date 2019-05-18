import {DialogService, DialogController} from 'aurelia-dialog';
import {inject} from 'aurelia-framework';
import {LogManager, View, autoinject} from "aurelia-framework";
import {ICompany} from "../interfaces/ICompany";
import {CompanyService} from "../services/company-service";
import {RouteConfig, NavigationInstruction, Router} from "aurelia-router";
import {Delete} from "./delete";
import {DeleteModal} from "../components/delete-modal";
import {DialogCancelableOperationResult} from "aurelia-dialog/dist/native-modules/dialog-result";


export var log = LogManager.getLogger('app.companies.index');

//https://www.tutorialspoint.com/aurelia/aurelia_dialog.html
@autoinject
export class Index {

  private companies: ICompany[] = [];
  private router: Router;
  private company: ICompany;
  
  constructor(
    private companyService: CompanyService,
    private dialogService: DialogService,
    private controller: DialogController,
    private dcor: DialogCancelableOperationResult)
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
            this.router.navigateToRoute("companiesIndex");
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
  
  
  created(owningView: View, myView: View){
    log.debug('created');
  }

  bind(bindingContext: Object, overrideContext: Object){
    log.debug('bind');
  }

  attached(){
    log.debug('attached');
    this.companyService.fetchAll().then(
      jsonData => {
        log.debug('jsonData', jsonData);
        this.companies = jsonData;
      }
    );
    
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
