import {LogManager, View, autoinject} from "aurelia-framework";
import {RouterConfiguration, Router} from 'aurelia-router';
import {BankService} from "../services/bank-service";
import {IBank} from "../interfaces/IBank";
import {json} from "aurelia-fetch-client";

export var log = LogManager.getLogger('app.banks.index');

@autoinject
export class Index {

  private banks: IBank[] = [];
  //private banks: {id: number, name: string}[] = [];
  
  constructor(private bankService: BankService){
    log.debug('constructor');
    //this.banks.push({id: 11, name : 'Seb', account : '1', iban: '', swiftBic: ''});
  }
  
  created(owningView: View, myView: View){
    log.debug('created');
  }

  bind(bindingContext: Object, overrideContext: Object){
    log.debug('bind');
  }

  attached(){
    log.debug('attached');
    this.bankService.fetchAll().then(
      jsonData => {
        log.debug('jsonData', jsonData);
        this.banks = jsonData;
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
