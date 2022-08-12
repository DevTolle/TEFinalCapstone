<template>
  <div class="background">
    <div class="form">
      <h1>Edit Card</h1>
      <div>
        <label for="question-area">Question</label>
        <textarea rows="3" maxlength="100" v-model="card.question"
        id="question-area" type="text-field" class="form-control"
        placeholder="Question" required autofocus />
      </div>
      <div class="entry-area">
        <label for="answer-area">Answer</label>
        <textarea rows="3" maxlength="150" v-model="card.answer"
        id="question-area" type="text" class="form-control" placeholder="Answer"
        required autofocus />
      </div>

      <button v-on:click="submitChanges()">Submit Changes</button>
    </div>
    
  </div>
</template>

<script>
import CardService from "../services/CardService.js";
export default {
  data() {
    return {
      card: {
        answer: "",
        question: "",
        cardId: 0,
        deckID: 0,
      },
    };
  },
  methods: {
    submitChanges() {
      CardService.modifyCard(this.card);
      this.$router.push({ name: "displayDeckList", params: {id: this.card.deckID}})
    }
  },
  created() {
    CardService.getCard(this.$route.params.id).then((response) => {
      if (response.status == 200) {
        this.card = response.data;
        this.card.cardId = parseInt(this.$route.params.id);
      }
    });
  },
};
</script>

<style>/*
#QADiv {
  display: inline-flex;
  justify-content: space-around;
  width: 100vw;
}

.entry-area {
  display: inline-flex;
  flex-grow: 1;
  flex-direction: column;
  margin: 0px, 10rem, 0px, 10rem;
}
*/
.form {
  max-width: 500px;
  margin: auto;
  background: white;
  padding: 10px;
  overflow: hidden;
}

.background {
  background-color: #FAD397;
  height: 100%;
  overflow: hidden;
}
</style>