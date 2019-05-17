import {LogManager, autoinject, View} from "aurelia-framework";
import {DialogController} from 'aurelia-dialog';
import {ICompany} from "../interfaces/ICompany";

export var log = LogManager.getLogger('app.holdingCompanies.delete');

@autoinject
export class Delete {
  controller : DialogController;
  holdingCompany : ICompany;
  constructor(controller : DialogController){
    this.controller = controller;
  }
  activate(holdingCompany : ICompany){
    this.holdingCompany = holdingCompany;
  }
  /*ok(){
    this.companyService.delete(this.holdingCompany.id).then(response => {
      if (response.status == 204 || response.status == 200) {
        this.router.navigateToRoute("companiesIndex");
      } else {
        log.debug('response', response);
      }
    });
  }*/
}
