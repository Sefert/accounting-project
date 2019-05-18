import {LogManager, autoinject, View} from "aurelia-framework";
import {DialogController} from 'aurelia-dialog';
import {ICompany} from "../interfaces/ICompany";
import {IBaseEntity} from "../interfaces/IBaseEntity";

export var log = LogManager.getLogger('app.components.delete');

@autoinject
export class DeleteModal<TEntity extends IBaseEntity> {
  controller : DialogController;
  model : TEntity;
  constructor(controller : DialogController){
    this.controller = controller;
  }
  activate(model : TEntity){
    this.model = model;
  }
}
