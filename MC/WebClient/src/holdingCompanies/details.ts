import {LogManager, View, autoinject} from "aurelia-framework";
import {RouteConfig, NavigationInstruction, Router} from "aurelia-router";
import {ICompany} from "../interfaces/ICompany";
import {CompanyService} from "../services/company-service";


export var log = LogManager.getLogger('app.banks.details');

@autoinject
export class Details {

  private company: ICompany;

  constructor(
    private router: Router,
    private companyService: CompanyService
  ) {
    log.debug('constructor');
  }


  // ============ View LifeCycle events ==============
  created(owningView: View, myView: View){
    log.debug('created');
  }

  bind(bindingContext: Object, overrideContext: Object){
    log.debug('bind');
  }

  attached(){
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
    log.debug('activate', params);
    this.companyService.fetch(params.id).then(
      company => {
        log.debug('HoldingCompany', company);
        this.company = company;
      }
    );

  }

  canDeactivate() {
    log.debug('canDeactivate');
  }

  deactivate() {
    log.debug('deactivate');
  }
}
