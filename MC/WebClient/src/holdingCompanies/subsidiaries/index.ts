import {LogManager, View, autoinject} from "aurelia-framework";
import {SubsidiaryService} from "../../services/subsidiary-service";
import {ICompany} from "../../interfaces/ICompany";

export var log = LogManager.getLogger('app.companies.index');

@autoinject
export class Index {

  private companies: ICompany[] = [];
  
  constructor(private subsidiaryService: SubsidiaryService){
    log.debug('constructor');
  }
  
  created(owningView: View, myView: View){
    log.debug('created');
  }

  bind(bindingContext: Object, overrideContext: Object){
    log.debug('bind');
  }

  attached(){
    log.debug('attached');
    this.subsidiaryService.fetchAll().then(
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
  
}
